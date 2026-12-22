from pathlib import Path
import os,struct,subprocess
root=Path(__file__).resolve().parents[1]
D=root/'build'
M=D/'mac'
M.mkdir(exist_ok=True,parents=True)
os.chdir(D)
zig=os.environ.get("ZIG","zig")
env=dict(os.environ,ZIG_LOCAL_CACHE_DIR=str(M/'cache'),ZIG_GLOBAL_CACHE_DIR=str(M/'objects'))
def lib(label,location,classes='',symbols=''):
    target='[ x86_64-macos, arm64-macos ]'
    lines=['--- !tapi-tbd','tbd-version: 4','targets: '+target,"install-name: '"+location+"'","current-version: 1","exports:","  - targets: "+target]
    if classes:lines+=["    objc-classes: [ "+', '.join(classes.split())+' ]']
    if symbols:lines+=["    symbols: [ "+', '.join(symbols.split())+' ]']
    (M/('lib'+label+'.tbd')).write_text('\n'.join(lines+['...','']))
lib('objc','/usr/lib/libobjc.A.dylib','','_objc_msgSend _objc_msgSend_stret _objc_msgSendSuper2 _objc_autoreleasePoolPush _objc_autoreleasePoolPop _objc_getClass __objc_empty_cache __objc_empty_vtable _objc_enumerationMutation _objc_exception_throw _objc_begin_catch _objc_end_catch _objc_exception_rethrow ___objc_personality_v0 _objc_opt_class _objc_opt_self _objc_alloc _objc_alloc_init _objc_opt_new _objc_retainAutoreleasedReturnValue _objc_release _objc_claimAutoreleasedReturnValue')
for label,items in [('Foundation','NSObject NSString NSURL NSBundle NSTimer NSRunLoop NSNumber NSData NSFileManager'),('AppKit','NSWindow NSApplication NSColor NSScreen NSEvent NSPanel NSImage'),('WebKit','WKWebView WKWebViewConfiguration WKUserContentController')]:
    extra='___CFConstantStringClassReference' if label=='Foundation' else ''
    ver='A' if label=='WebKit' else 'C'
    lib(label,'/System/Library/Frameworks/'+label+'.framework/Versions/'+ver+'/'+label,items,extra)
parts=[]
for a in ['aarch64','x86_64']:
    cmd=[zig,'cc','-target',a+'-macos.12.0','-O2','-g0','-fno-objc-arc','-Werror=implicit-function-declaration',root/'src/macos/Prism.m','-Lmac','-lobjc','-lFoundation','-lAppKit','-lWebKit','-o','mac/'+a]
    subprocess.run(cmd,check=True,env=env)
    binary=(M/a).read_bytes()
    assert binary[:4]==b'\xcf\xfa\xed\xfe'
    cpu,sub=struct.unpack_from('<II',binary,4)
    n=struct.unpack_from('<I',binary,16)[0]
    p=32; dylibs=[];sig=False
    for i in range(n):
        typ,sz=struct.unpack_from('<II',binary,p)
        if typ==12:dylibs.append(binary[p+24:p+sz].split(b'\0')[0].decode())
        if typ==29:
            sig=True
            off,ln=struct.unpack_from('<II',binary,p+8)
            assert binary[off:off+4]==b'\xfa\xde\x0c\xc0' and off+ln<=len(binary)
        p+=sz
    print(a,hex(cpu),hex(sub),len(binary),sig,dylibs)
    assert any('WebKit' in l for l in dylibs) and (a!='aarch64' or sig)
    parts.append((cpu,sub,binary))
blob=bytearray(16384)
struct.pack_into('>II',blob,0,0xcafebabe,2)
for j,(cpu,sub,binary) in enumerate(parts):
    blob.extend(b'\0'*(-len(blob)%16384))
    struct.pack_into('>IIIII',blob,8+20*j,cpu,sub,len(blob),len(binary),14)
    blob.extend(binary)
(M/'Prism').write_bytes(blob)
