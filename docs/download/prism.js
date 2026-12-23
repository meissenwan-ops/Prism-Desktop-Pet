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

const $=s=>document.querySelector(s);
const buttons=[...document.querySelectorAll('#systems button')];
const download='https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/download/v1.10.0/Prism-';
const systems={
 windows:['Windows 版','Windows.zip','Windows 10 / 11　·　26.4 MB　·　解压后双击 Prism.exe','需要 .NET Framework 4.8。分别调好三种配色，核对并勾选后锁定名字和颜色。之后可用滚轮切换。'],
 mac:['Mac 预览版','macOS-Universal.zip','macOS 12+　·　Intel 和 Apple 芯片　·　5.6 MB','解压后打开 Prism.app。Mac 版未经 Apple 开发者签名和公证，可能被系统拦截。你也可以直接在线试玩。'],
 linux:['Linux 预览版','Linux.tar.gz','Linux　·　4.7 MB　·　推荐 X11 或 XWayland','解压后在 Prism 文件夹中运行 ./Prism，需要 Python 3、PyGObject、GTK 3 与 WebKitGTK 4.1。部分桌面环境可能限制置顶和移动。'],
 web:['直接玩','Web.zip','手机、平板、电脑都能玩　·　离线包 4.5 MB','在线体验直接在浏览器中打开。离线包解压后打开 Prism.html。领养记录仅存在当前浏览器。']
};
function setLink(s,href,icon,label){
 const a=$(s);a.href=href;
 a.querySelector('use').setAttribute('href','#'+icon);
 a.querySelector('span').textContent=label;
}
const englishSystems={
 windows:['Get for Windows','Windows.zip','Windows 10 / 11  ·  26.4 MB  ·  Unzip and open Prism.exe','Requires .NET Framework 4.8. Adjust each color separately. Review and lock the name and all three colors once. Scroll to switch between them.'],
 mac:['Mac preview','macOS-Universal.zip','macOS 12+  ·  Intel and Apple silicon  ·  5.6 MB','Unzip and open Prism.app. This preview has no Apple Developer ID signature or notarization. If macOS blocks it, try the web version.'],
 linux:['Linux preview','Linux.tar.gz','Linux  ·  4.7 MB  ·  X11 or XWayland recommended','Extract the archive and run ./Prism from the Prism folder. Requires Python 3, PyGObject, GTK 3 and WebKitGTK 4.1. Some desktops restrict window movement and pinning.'],
 web:['Play now','Web.zip','Phone, tablet or desktop  ·  4.5 MB offline','For offline play, unzip and open Prism.html in a browser. Your pet’s details live in the current browser. The web version stays on this page and has no scheduled messages.']
};
const enText={
 '留言板':'Feedback','版本说明':'Release notes','网页':'Web','点一下，换个模样':'Tap to change form',
 '想让它学会什么？去留言':'Suggest a feature','深蓝毛绒':'Deep Blue','春水流光':'Spring Tide','浅樱粉':'Blossom Pink',
 '小龙男':'White dragon · boy','小龙女':'White dragon · girl','蓝帽毛球':'Blue Pom',
 '选择系统':'Choose a platform','选择预览形态':'Choose a look','形态预览':'Preview Prism','预览下一个形态':'Show the next look','下载':'Download'
};
const ui=[];
for(const selector of ['nav a:first-of-type','.version','.caption','[data-os=web]','footer>a']){
 const el=$(selector);
 for(const text of el.childNodes){
  if(text.nodeType!==3||!enText[text.nodeValue.trim()])continue;
  const zh=text.nodeValue;
  ui.push(en=>text.nodeValue=en?enText[zh.trim()]:zh)
 }
}
for(const el of document.querySelectorAll('[aria-label]')){
 const zh=el.getAttribute('aria-label');
 if(enText[zh])ui.push(en=>el.setAttribute('aria-label',en?enText[zh]:zh))
}
for(const sel of ['.intro h1','.intro p']){
 const el=$(sel),zh=el.innerHTML;
 const en=sel.endsWith('h1')?'Meet your<br><em>desktop whale</em>':'Tune three colors separately, then confirm once.<br>Triple-tap to transform. Drag Blue Pom to spin 360°.';
 ui.push(english=>el.innerHTML=english?en:zh)
}
function localizeSite(){
 const en=prismLanguage.en;
 document.title=en?'Prism · A fluffy desktop whale for Windows, Mac and Linux':'Prism 小鲸鱼 · 桌宠下载与在线体验';
 ui.forEach(fn=>fn(en));
 $('#language').textContent=en?'简体中文':'English';
 $('#language').lang=en?'zh-CN':'en';
 $('#language').setAttribute('aria-label',en?'切换至简体中文':'Switch to English');
}
let chosenOs='';
function choose(os){
 chosenOs=os;
 const en=prismLanguage.en;
 const [name,file,info,help]=(en?englishSystems:systems)[os],online=os==='web';
 const demo='../?lang='+prismLanguage.value+'&v=1.10.0';
 buttons.forEach(b=>b.setAttribute('aria-pressed',String(b.dataset.os===os)));
 setLink('.primary',online?demo:download+file,online?'play':'down',en?name:online?'直接在线玩':'下载 '+name);
 setLink('.secondary',online?download+file:demo,online?'down':'play',en?(online?'Offline ZIP':'Try online'):(online?'下载离线包':'在线试玩'));
 $('#info').textContent=info;
 $('#help').textContent=help;
 $('.guide details').open=false;
 $('.guide summary').textContent=en?
  ({windows:'Setup and requirements',mac:'Unnotarized preview · Pending Mac testing',linux:'Requirements · Pending Linux testing',web:'Browser only · No overlay or reminders'})[os]:
  (online?'仅限页面内互动，无悬浮或定时问候':os==='windows'?'安装与兼容说明':os==='mac'?'未经 Apple 公证 · 尚未真机测试':'依赖与运行说明 · 尚未真机测试');
}
localizeSite();
$('#language').onclick=()=>{prismLanguage.switch();localizeSite();choose(chosenOs);show(index);draw()};

buttons.forEach(b=>b.onclick=()=>choose(b.dataset.os));
const platform=navigator.userAgentData?.platform||navigator.platform||'';
const mobile=/iPhone|iPad|Android|Mobile/i.test(navigator.userAgent)||(/Mac/.test(platform)&&navigator.maxTouchPoints>1);
choose(mobile?'web':/Win/i.test(platform)?'windows':/Mac/i.test(platform)?'mac':/Linux/i.test(platform)?'linux':'web');
const forms=[...document.querySelectorAll('.forms button')];let index=0;
// Warm just the portrait the visitor is about to select. The thumbnails
// are independent so a slow or failed request never leaves a blank stage.
const portraits=new Map();
function preloadPortrait(button){
 const url=button.dataset.portrait;
 if(!portraits.has(url)){
  const image=new Image();
  image.onload=()=>{
   if(forms[index]===button)$('#friend').src=image.src;
  };
  image.onerror=()=>{
   portraits.delete(url);
   if(forms[index]===button)$('#friend').src=button.querySelector('img').src;
  };
  image.src=url;
  portraits.set(url,image);
 }
 return portraits.get(url);
}
function displayPortrait(button,pet){
 const image=preloadPortrait(button);
 if(image.complete && image.naturalWidth)pet.src=image.src;
 else if(pet.src!==image.src)pet.src=button.querySelector('img').src;
}
for(const button of forms){
 for(const event of ['pointerenter','focus']){
  button.addEventListener(event,()=>preloadPortrait(button));
 }
}
function show(k){
 index=k;
 const current=forms[k];
 forms.forEach((b,i)=>b.setAttribute('aria-pressed',String(i===k)));
 const pet=$('#friend');
 displayPortrait(current,pet);
 pet.alt=$('#pose').textContent=prismLanguage.en?enText[current.dataset.name]:current.dataset.name;
 if(!matchMedia('(prefers-reduced-motion: reduce)').matches)pet.animate([{transform:'scale(.91)'},{transform:'scale(1.035)',offset:.62},{transform:'scale(1)'}],{duration:340,easing:'ease-out'});
}
forms.forEach((b,i)=>b.onclick=()=>show(i));
$('.mascot').onclick=()=>show((index+1)%forms.length);
function night(cv,mini=false){
 const w=cv.clientWidth,h=cv.clientHeight,ratio=Math.min(devicePixelRatio||1,2);
 if(!w||!h)return;
 cv.width=Math.round(w*ratio);cv.height=Math.round(h*ratio);
 const c=cv.getContext('2d');c.scale(ratio,ratio);
 let seed=329;
 function rnd(){return ((seed=Math.imul(1664525,seed)+1013904223>>>0)/4294967296)}
 function glow(x,y,r,col){const g=c.createRadialGradient(x,y,0,x,y,r);g.addColorStop(0,col);g.addColorStop(1,'transparent');c.fillStyle=g;c.fillRect(x-r,y-r,r*2,r*2)}
 const phone=w<=850&&!mini;
 for(let i=0;i<w*h/1730;i++){
  const x=rnd()*w,y=rnd()*h;
  const r=.25+rnd()**3*1.15;
  c.fillStyle='rgba(189,218,255,'+(.09+rnd()*.57)+')';
  c.beginPath();c.arc(x,y,r,0,Math.PI*2);c.fill();
  if(r>1.29)glow(x,y,r*5,'#6099ff55');
 }
 const sparkle=(x,y,r)=>{
  glow(x,y,2.7*r,'#9398ff93');
  c.fillStyle='#d4f8ff';c.beginPath();c.moveTo(x,y-r);
  c.quadraticCurveTo(x,y,x+r*.76,y);c.quadraticCurveTo(x,y,x,y+r);
  c.quadraticCurveTo(x,y,x-r*.76,y);c.quadraticCurveTo(x,y,x,y-r);c.fill()
 };
 const catalog=mini?[[.54,.28,6],[.65,.6,4],[.92,.4,6],[.49,.78,3]]:phone?[[.14,.32,5],[.8,.38,6],[.18,.48,4],[.9,.2,4]]:[[.57,.34,7],[.85,.21,9],[.91,.57,5],[.54,.54,4],[.06,.33,4],[.67,.15,4],[.21,.88,5]];
 for(let [a,b,r] of catalog)sparkle(a*w,b*h,r);
 c.globalCompositeOperation='lighter';
 for(let layer=0;layer<2;layer++){
  for(let i=0;i<42;i++){
   const t=i/41;
   const g=c.createLinearGradient(0,0,w,0);
   g.addColorStop(0,'#6294ff26');g.addColorStop(.21,'#66a0ff00');
   g.addColorStop(.41,'#784aff00');g.addColorStop(.67,layer?'#7370ff58':'#40caff61');g.addColorStop(.87,'#7164ff75');g.addColorStop(1,layer?'#e48bff7d':'#56c7ff8d');
   c.strokeStyle=g;c.globalAlpha=(.14+.33*Math.sin(t*Math.PI))*(phone?.46:1);
   c.lineWidth=.52;c.beginPath();
   const k=layer?.07:0;
   c.moveTo(-5,h*(.6+.2*t));
   c.bezierCurveTo(.25*w,(1.18-t*.23)*h,.37*w,(.35+t*.5)*h,.69*w,(.61+k+t*.06)*h);
   c.bezierCurveTo(.91*w,(.84-k+t*.065)*h,.97*w,(.28+.41*t+k)*h,1.1*w,(.27+.3*t-k)*h);
   c.stroke();
  }
 }
 c.globalAlpha=1;c.globalCompositeOperation='source-over'
}
const draw=()=>night($('#sky'));show(0);
draw();let resize;addEventListener('resize',()=>{clearTimeout(resize);resize=setTimeout(draw,80)});
