const prismLanguage=(()=>{
  const key='prism.language.1',param=new URLSearchParams(location.search).get('lang');
  function saved(){try{return localStorage.getItem(key)}catch{return null}}
  const supported=s=>s==='en'||s==='zh';
  const boot=supported(param)?param:saved();
  let current=supported(boot)?boot:/^zh(?:-|$)/i.test(navigator.language)?'zh':'en';
  function apply(){
    document.documentElement.lang=current==='zh'?'zh-CN':'en';
    if(supported(param)||saved()||manual)try{localStorage.setItem(key,current)}catch{}
  }
  let manual=false;
  apply();
  return {
    get value(){return current},
    get en(){return current==='en'},
    switch(){
      current=current==='en'?'zh':'en';manual=true;apply();
      if(location.protocol.startsWith('http'))try{
        const u=new URL(location.href);u.searchParams.set('lang',current);
        history.replaceState(null,'',u)
      }catch{}
    }
  };
})();

const english={
 'Prism · 小鲸鱼':'Prism · Desktop Pet',
 '领养一只小鲸鱼':'Adopt a whale',
 '点选每件外衣分别调色，最后选中的就是初始配色。':'Adjust each look separately. The last one you pick is your starting look.',
 '我已核对名字和三套配色，确认后不能再修改。':'I’ve checked the name and all three colors. I understand they’re final.',
 '春水流光':'Spring Tide','深蓝毛绒':'Deep Blue','浅樱粉':'Blossom Pink',
 '小鲸鱼':'Whale','长发小龙男':'White dragon · boy','小龙女':'White dragon · girl','蓝帽毛球':'Blue Pom',
 '微调色相':'Adjust hue','重置':'Reset','它叫什么名字？':'Name your whale','1 至 12 个字符':'1–12 characters',
 '给小鲸鱼起个名字':'Enter a name','确认后，名字与色相会保存在这台设备上，不能再修改。':'Your name and hue are saved on this device and cannot be changed.',
 '返回':'Back','正在准备小鲸鱼…':'Getting ready…','退出':'Quit','Prism 桌宠':'Prism desktop pet','换色':'Color','变身':'Transform','转一圈':'Spin','大小和帮助':'Size, language and help',
 '小号':'Small','中号':'Medium','大号':'Large','切换置顶':'Toggle always on top','怎么玩':'How to play','退出 Prism':'Quit Prism','收起':'Close',
 '取一个 1 至 12 个字符的名字吧。':'Enter a name with 1–12 characters.',
 '请允许本地存储，再确认领养。':'Enable local storage to save your adoption.',
 '无法读取领养信息，请检查本地存储。':'Could not read your adoption. Check local storage.',
 '没能载入动画。请用新版浏览器打开完整文件。':'Could not load the animation. Try a newer browser with the full file.',
 '点一下打招呼，点两下跳起，连点三下变身':'Tap to wave, double-tap to jump, triple-tap to transform.',
 '右键拖动或按住 Shift 拖动毛球转身。连点三下变回鲸鱼。':'Right-drag or Shift-drag to spin Blue Pom. Triple-tap to return to the whale.',
 '点一下打招呼，双击跳起，三击变身。滚动滚轮换色，拖到顶端松手看弹跳。':'Tap to wave, double-tap to jump, triple-tap to transform. Scroll to change color. Drag to the top and release to bounce.',
 '早安，小星星！':'Morning, little star!','早呀，我的小太阳！':'Hello, sunshine!','见到你真开心！':'So happy to see you!','早呀，我在这儿陪你。':'Morning! I’m here with you.',
 '快下班了，加油！':'Almost done. You’ve got this!','再坚持一小会儿，马上下班啦！':'Hang in there, it’s almost time!','快下班啦，记得把文件存好哦！':'Almost time to go. Save your work!'
};
function tr(s){return prismLanguage.en?(english[s]||s):s}
function localizeApp(){
 const localized=[];
 for(const root of [document.querySelector('title'),document.getElementById('setup'),document.getElementById('dock'),document.getElementById('menu')]){
   const walker=document.createTreeWalker(root,NodeFilter.SHOW_TEXT);
   while(walker.nextNode()){
     const node=walker.currentNode,s=node.nodeValue.trim();
     if(english[s])localized.push(()=>node.nodeValue=tr(s))
   }
 }
 for(const [id,key] of [['name','placeholder'],['more','aria-label']]){
   const el=$(id),s=el.getAttribute(key);localized.push(()=>el.setAttribute(key,tr(s)))
 }
 function update(){
  localized.forEach(fn=>fn());
  for(const id of ['languageSetup','languageMenu'])$(id).textContent=prismLanguage.en?'简体中文':'English';
  if(ready){sample();step(confirming)}
  refreshRetry();
  if(!view.hidden){hide();dress()}
 }
 update();
 $('languageSetup').onclick=()=>{prismLanguage.switch();update()};
 $('languageMenu').onclick=()=>{closeMenu();prismLanguage.switch();update()};
}

'use strict';
const $=id=>document.getElementById(id),cap=(v,l,h)=>Math.max(l,Math.min(v,h)),now=()=>performance.now();
const host=window.webkit?.messageHandlers?.prism;
const native=!!host, tell=(k,...args)=>host?.postMessage([k,...args].join(' '));
const pet=$('pet'),ctx=pet.getContext('2d'),view=$('stage'),menu=$('menu'),bubble=$('bubble');
document.body.classList.toggle('native',native);
// Static artwork is embedded in the document, so even a fully offline
// connection after first paint can still show all the characters.
const previews = Array.from(document.querySelectorAll('#choices img'));
for (const src of extraPreviews) {
  const im = new Image();
  im.src = src;
  previews.push(im);
}
const imgs = [null, null, null];
const loading = [false, false, false];
const failures = new Set();

function refreshRetry() {
  const button = $('retryMotion');
  button.hidden = failures.size === 0;
  button.textContent = prismLanguage.en ? 'Retry animations' : '重新加载动画';
}

function loadMotion(k) {
  if (loading[k] || imgs[k]) return;
  loading[k] = true;
  const im = new Image();
  const timer = setTimeout(() => finish(false), 30000);
  function finish(ok) {
    clearTimeout(timer);
    im.onload = im.onerror = null;
    loading[k] = false;
    if (ok) {
      imgs[k] = im;
      if(k===2)upgradePreviews(im);
      failures.delete(k);
    } else {
      failures.add(k);
    }
    refreshRetry();
    if (k === 0) loadMotion(1);
  }
  const [width,height]=[[1536,4160],[3072,4992],[2304,1872]][k];
  im.onload = () => finish(im.naturalWidth===width && im.naturalHeight===height);
  im.onerror = () => finish(false);
  const retry = failures.has(k) && !textures[k].startsWith('data:');
  im.src = textures[k] + (retry ? '?retry=' + Date.now() : '');
}

$('retryMotion').onclick = () => {
  for (const k of failures) loadMotion(k);
};
const raw=document.createElement('canvas');raw.width=192;raw.height=208;
const rc=raw.getContext('2d',{willReadFrequently:true});
const choices=Array.from($('choices').children),colors=['春水流光','深蓝毛绒','浅樱粉'],shapes=['小鲸鱼','长发小龙男','小龙女','蓝帽毛球'];
let palette=1,form=0,selected=null,ready=false,confirming=false,size=native?172:232;
let x=0,y=0,mouseX=0,mouseY=0,lookX=0,lookY=0,at=0,acted=0,action=0,lastClick=-1000,clicks=0,held,swirl=0,spun=-5000,auto=-5000;
let prior=0,trail=[],hovering=false,dropping=false,speed=0,bounces=0,fallY=0,edge=-1,landed=-999,wheel=0,rolled=-999;
let bounds={x:0,y:0,w:innerWidth,h:innerHeight},stored=false,lit=0;
const profileKey='prism.adoption.1';
function warn(text){$('warning').hidden=!text;$('warning').textContent=text}
const hues = [0, 0, 0];
const readings = choices.map(button=>button.appendChild(document.createElement('output')));
function upgradePreviews(atlas){
  choices.forEach((btn,k)=>{
    const image=btn.querySelector('img');
    const canvas=document.createElement('canvas');
    canvas.width=576;canvas.height=624;
    canvas.style.filter=image.style.filter;
    canvas.getContext('2d').drawImage(atlas,k*576,0,576,624,0,0,576,624);
    canvas.setAttribute('aria-hidden','true');
    btn.prepend(canvas);
    image.hidden=true;
  });
}
function sample(){
  choices.forEach((btn,k)=>{
    btn.setAttribute('aria-pressed', String(k===palette));
    btn.firstElementChild.style.filter='hue-rotate('+hues[k]+'deg)';
    readings[k].textContent=(hues[k]>0?'+':'')+hues[k]+'°';
    readings[k].hidden=!confirming;
  });
  $('hue').value=hues[palette];
  $('value').textContent=readings[palette].textContent;
  $('tintLabel').textContent=tr(colors[palette])+' · '+tr('微调色相');
}
choices.forEach((btn,k)=>btn.onclick=()=>{if(!confirming){palette=k;sample()}});
$('hue').oninput=()=>{if(!confirming){hues[palette]=Number($('hue').value);sample()}};
$('reset').onclick=()=>{if(!confirming){hues[palette]=0;sample()}};
$('ack').onchange=()=>{$('accept').disabled=confirming&&!$('ack').checked};
function step(review){
  confirming=review;
  $('setup').classList.toggle('reviewing',review);
  for(const node of [...choices,$('name'),$('reset'),$('hue')])node.disabled=review;
  $('editing').hidden=review;
  $('back').hidden=$('review').hidden=!review;
  $('ack').checked=false;
  $('accept').disabled=review;
  $('chosenName').textContent=$('name').value.trim();
  $('startingLook').textContent=(prismLanguage.en?'Starting look':'初始配色')+' · '+tr(colors[palette]);
  document.querySelector('#setup h1').textContent=review?
    (prismLanguage.en?'Review your colors':'核对名字和三套配色'):tr('领养一只小鲸鱼');
  $('accept').textContent=review?(prismLanguage.en?'Confirm and lock':'确认并锁定'):
    (prismLanguage.en?'Review name and colors':'核对名字和三套配色');
  $('notice').textContent=review?
    (prismLanguage.en?'You can still switch among your three saved looks.':'领养后仍能随时切换三套已保存的配色。'):
    (prismLanguage.en?'You can go back and edit before you confirm.':'确认前可以返回修改，重置只影响当前选中的配色。');
  sample();
  warn('');
}
function readAdoption(){
  const profile=JSON.parse(localStorage.getItem(profileKey)||'null');
  if(!profile)return null;
  // Preserve the existing key and the original one-time lock.
  const values=profile.hues ?? [profile.hue,profile.hue,profile.hue];
  if(!Array.isArray(values)||values.length!==3||!values.every(h=>Number.isInteger(h)&&Math.abs(h)<=180)||
     ![0,1,2].includes(profile.palette)||typeof profile.name!=='string')throw Error('Invalid adoption');
  return {...profile,hues:values};
}
$('back').onclick=()=>step(false);
$('cancel').onclick=$('quit').onclick=()=>tell('quit');
$('accept').onclick=()=>{
  const name=$('name').value.trim();
  const len=Intl.Segmenter?[...new Intl.Segmenter().segment(name)].length:[...name].length;
  if(!name||len>12||/[\p{Cc}\u2028\u2029\u202a-\u202e\u2066-\u2069]/u.test(name)||!/[^\p{Cf}\p{Z}\p{M}⠀]/u.test(name))return warn(tr('取一个 1 至 12 个字符的名字吧。'));
  if(!confirming)return step(true);
  if(!$('ack').checked||$('accept').disabled)return;
  const candidate={name,palette,hues:hues.slice(),version:2};
  $('accept').disabled=true;
  try{
    if(!localStorage.getItem(profileKey))localStorage.setItem(profileKey,JSON.stringify(candidate));
    selected=readAdoption();if(!selected)throw Error();
  }catch{$('accept').disabled=false;return warn(tr('请允许本地存储，再确认领养。'))}
  launch(true)
};
function launch(first){
  palette=selected.palette;pet.title=selected.name;$('title').textContent=selected.name;
  $('setup').hidden=true;view.hidden=false;reset();dress();at=now();
  if(first){action=1;acted=at}
  tell('ready',size);
  requestAnimationFrame(draw);
  if(native){setInterval(greeting,15000);setTimeout(greeting,1200)}
}
localizeApp();
// Set up immediately. A returning pet may call reset(), so finish
// initializing the rest of the script before restoring a profile.
document.addEventListener('DOMContentLoaded', () => {
  ready = true;
  sample();
  step(false);
  $('accept').disabled = false;
  loadMotion(0);
  loadMotion(2);
  try {
    selected = readAdoption();
  } catch {
    return warn(tr('无法读取领养信息，请检查本地存储。'));
  }
  if (selected) launch(false);
});
const px=n=>n+'px';
function layout(){
  pet.style.width=px(size);pet.style.height=px(size*208/192);pet.style.left=px(x);pet.style.top=px(y);placeText()
}
function reset(){
  if(!native)bounds={x:0,y:0,w:innerWidth,h:innerHeight};
  size=Math.min(size,innerWidth-10,(innerHeight-(native?2:72))*.92);
  x=(innerWidth-size)/2;y=native?innerHeight-size*208/192-4:Math.max(0,innerHeight*.43-size*.55);
  mouseX=innerWidth/2;mouseY=innerHeight/2;layout();dropping=false;
  const layer=$('stars');layer.width=innerWidth;layer.height=innerHeight;
}
window.addEventListener('resize',()=>{if(!view.hidden)reset()});
function spinPrompt(){
  const touch=matchMedia('(pointer: coarse)').matches;
  if(touch)return prismLanguage.en?'Hold me, then drag sideways for a 360° spin!':'长按我，左右拖动试试转 360°！';
  return prismLanguage.en?"Right-drag me sideways for a 360° spin!":"按住右键左右拖我，试试转 360°！";
}
let spinTip=false;
function hideSpinTip(){if(spinTip)hide()}
function dress(){
  $('subtitle').textContent=tr(form?shapes[form]:colors[palette]);
  $('dye').hidden=!!form;$('spin').hidden=form!==3;
  $('hint').textContent=form===3?spinPrompt():tr('点一下打招呼，点两下跳起，连点三下变身');
  pet.style.filter=form?'none':'hue-rotate('+selected.hues[palette]+'deg)';
  pet.setAttribute('aria-label',selected.name+' · '+$('subtitle').textContent);
}
function change(){
  hideSpinTip();
  form=(form+1)%4;clicks=0;action=0;at=now();swirl=0;auto=spun=-5000;dress();splash(14);
  if(native && form===3 && bubble.hidden){
    say(spinPrompt(),'',5800);
    spinTip=true;
  }
}
function dye(direction){
  if(form)return;
  palette=(palette+direction+3)%3;action=0;at=now();clicks=0;dress()
}
$('dye').onclick=()=>dye(1);$('morph').onclick=change;
$('spin').onclick=()=>{auto=at=now();spun=-5000};
pet.addEventListener('wheel',e=>{
  e.preventDefault();let t=now();
  if(held||form||!menu.hidden||t-rolled<225)return;
  if(Math.sign(wheel)!==Math.sign(e.deltaY))wheel=0;
  wheel+=e.deltaY*(e.deltaMode?35:1);
  if(Math.abs(wheel)>=32){dye(-Math.sign(wheel));rolled=t;wheel=0}
},{passive:false});
function tap(){
  const t=now();clicks=t-lastClick<=450?clicks+1:1;lastClick=at=acted=t;
  if(clicks===3)return change();
  action=clicks;
}
function closeMenu(){menu.hidden=true;tell('menu',0)}
function popup(mx,my){
  menu.hidden=false;tell('menu',1);
  menu.style.left=px(cap(mx,4,innerWidth-menu.offsetWidth-5));
  menu.style.top=px(cap(my,4,innerHeight-menu.offsetHeight-5))
}
$('more').onclick=()=>menu.hidden?popup(innerWidth/2-60,innerHeight-215):closeMenu();
$('top').onclick=()=>{tell('top');closeMenu()};$('done').onclick=closeMenu;
$('help').onclick=()=>{
  closeMenu();say(form===3?tr('右键拖动或按住 Shift 拖动毛球转身。连点三下变回鲸鱼。'):tr('点一下打招呼，双击跳起，三击变身。滚动滚轮换色，拖到顶端松手看弹跳。'),'',8500)
};
menu.querySelectorAll('[data-size]').forEach(b=>b.onclick=()=>{
  size=+b.dataset.size;closeMenu();tell('size',size);reset()
});
addEventListener('pointerdown',e=>{if(!menu.hidden&&!menu.contains(e.target)&&e.target!==$('more'))closeMenu()});
addEventListener('contextmenu',e=>e.preventDefault());
addEventListener('keydown',e=>{if(view.hidden)return;if(e.key==='Escape'){if(!menu.hidden)closeMenu();else tell('quit')}else if(e.target===pet&&e.key==='Enter')tap()});
function coord(e){
  if(!native)return [e.clientX,e.clientY];
  if(e.screenX||e.screenY)return [e.screenX,e.screenY];
  return [bounds.x+e.clientX,bounds.y+e.clientY]
}
pet.onpointerdown=e=>{
  if(held||e.button>2||e.button===1)return;
  e.preventDefault();const [sx,sy]=coord(e);
  held={id:e.pointerId,sx,sy,local:e.clientX,ox:native?bounds.x:x,oy:native?bounds.y:y,button:e.button,angle:swirl,
        touch:e.pointerType==='touch',spin:form===3&&(e.shiftKey||e.button===2),drag:false,time:now()};
  pet.setPointerCapture(e.pointerId);tell('hold',1);edge=-1;at=now();dropping=hovering=false
};
function cursor(mx,my){mouseX=mx;mouseY=my}
window.prismPointer=(mx,my,wx,wy,w,h)=>{cursor(mx,my);bounds={x:wx,y:wy,w,h}};
function place(X,Y){
  if(native){tell('move',Math.round(X),Math.round(Y));bounds.x=X;bounds.y=Y}
  else{x=X;y=Y;layout()}
}
const floor=()=>Math.max(0,bounds.h-(native?innerHeight:size*208/192+76));
const ceiling=()=>native?-Math.round(y+size*.08):0;
addEventListener('pointermove',e=>{
  cursor(e.clientX,e.clientY);
  if(!held||e.pointerId!==held.id)return;
  const [sx,sy]=coord(e),dx=sx-held.sx,dy=sy-held.sy,t=now();
  if(!held.drag){
    if(Math.hypot(dx,dy)<5)return;
    if(form===3&&held.touch&&t-held.time>380)held.spin=true;
    if(held.button===2&&!held.spin)return;
    held.drag=true
  }
  at=t;clicks=0;
  if(held.spin){hideSpinTip();auto=-5000;spun=t;swirl=held.angle+(e.clientX-held.local)*96/240;return}
  const tx=cap(held.ox+dx,native?-x:0,bounds.w-(native?innerWidth-x:size)),ty=cap(held.oy+dy,ceiling(),floor());
  if(ty<=ceiling()+12){if(edge<0)edge=t}else edge=-1;
  held.dir=dx>0?1:2;place(tx,ty);
  if(t-lit>34){splash(2);lit=t}
});
function end(e,cancel=false){
  if(!held||held.id!==e.pointerId)return;
  const h=held;held=null;tell('hold',0);at=now();
  if(pet.hasPointerCapture(e.pointerId))pet.releasePointerCapture(e.pointerId);
  if(cancel){edge=-1;return}
  if(!h.drag){
    if(h.button===2)popup(e.clientX,e.clientY);else tap()
  }else if(h.spin){spun=at}
  else if(edge>=0){
    hovering=at-edge>=1000;dropping=!hovering;fallY=ceiling();speed=0;bounces=0;
    place(native?bounds.x:x,fallY)
  }
  edge=-1
}
pet.onpointerup=e=>end(e);pet.onpointercancel=pet.onlostpointercapture=e=>end(e,true);
function physics(t,dt){
  if(!dropping)return;
  for(let ms=dt;ms>0&&dropping;ms-=8){
    let h=Math.min(ms,8)*.001;speed+=3100*h;fallY+=speed*h;
    if(fallY>=floor()){landed=t;fallY=floor();dropping=bounces++<5&&speed>55;speed=-Math.min(1550,speed*.59)}
  }
  place(native?bounds.x:x,fallY)
}
let dismiss,waitFade,text='',translation='';
function placeText(){
  if(bubble.hidden)return;
  bubble.style.left=px(cap(x+(size-bubble.offsetWidth)/2,4,innerWidth-bubble.offsetWidth-4));
  bubble.style.top=px(cap(y-bubble.offsetHeight+size*.14,3,innerHeight-bubble.offsetHeight-4))
}
function say(msg,cn,duration){
  spinTip=false;
  clearTimeout(dismiss);clearTimeout(waitFade);text=msg;translation=cn;
  bubble.hidden=false;bubble.style.opacity=1;bubble.textContent=msg;placeText();tell('speech',1);
  dismiss=setTimeout(()=>{bubble.style.opacity=0;waitFade=setTimeout(hide,500)},duration-500)
}
function hide(){spinTip=false;clearTimeout(dismiss);clearTimeout(waitFade);bubble.hidden=true;tell('speech',0)}
bubble.onclick=hide;
for(const el of [pet,bubble]){
  el.onpointerenter=()=>{if(!bubble.hidden&&translation){bubble.textContent=translation;placeText()}};
  el.onpointerleave=()=>{if(!bubble.hidden){bubble.textContent=text;placeText()}}
}
function greeting(d=new Date()){
  const m=d.getHours()*60+d.getMinutes(),am=m>=570&&m<720;
  if(!am&&!(m>=1065&&m<1080&&d.getDay()>0&&d.getDay()<6))return;
  const key='prism.'+(am?'morning':'cheer'),day=d.toDateString();
  if(localStorage.getItem(key)===day)return;
  const lines=am?[['¡Buenos días, estrella!',tr('早安，小星星！')],['¡Hola, rayito de sol!',tr('早呀，我的小太阳！')],['¡Qué alegría verte!',tr('见到你真开心！')],['¡Buenos días! Aquí estoy.',tr('早呀，我在这儿陪你。')]]:[[tr('快下班了，加油！'),''],[tr('再坚持一小会儿，马上下班啦！'),''],[tr('快下班啦，记得把文件存好哦！'),'']];
  say(...lines[d.getDate()%lines.length],am?15000:11000);localStorage.setItem(key,day)
}
