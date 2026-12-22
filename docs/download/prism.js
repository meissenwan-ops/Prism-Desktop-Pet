const $=s=>document.querySelector(s);
const buttons=[...document.querySelectorAll('#systems button')];
const download='https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/download/v1.8.0/Prism-';
const systems={
 windows:['Windows 版','Windows.zip','Windows 10 / 11　·　13.6 MB　·　解压后双击 Prism.exe','需要 .NET Framework 4.8。名字和色相确认后固定，滚轮可切换三种配色。'],
 mac:['Mac 预览版','macOS-Universal.zip','macOS 12+　·　Intel 和 Apple 芯片　·　3.3 MB','解压后打开 Prism.app。Mac 版未经 Apple 开发者签名和公证，可能被系统拦截。你也可以直接在线试玩。'],
 linux:['Linux 预览版','Linux.tar.gz','Linux　·　2.3 MB　·　推荐 X11 或 XWayland','解压后在 Prism 文件夹中运行 ./Prism，需要 Python 3、PyGObject、GTK 3 与 WebKitGTK 4.1。部分桌面环境可能限制置顶和移动。'],
 web:['直接玩','Web.zip','手机、平板、电脑都能玩　·　离线包 2.2 MB','在线体验直接在浏览器中打开。离线包解压后打开 Prism.html。领养记录仅存在当前浏览器。']
};
function setLink(s,href,icon,label){
 const a=$(s);a.href=href;
 a.querySelector('use').setAttribute('href','#'+icon);
 a.querySelector('span').textContent=label;
}
function choose(os){
 const [name,file,info,help]=systems[os],online=os==='web';
 buttons.forEach(b=>b.setAttribute('aria-pressed',String(b.dataset.os===os)));
 setLink('.primary',online?'../':download+file,online?'play':'down',online?'直接在线玩':'下载 '+name);
 setLink('.secondary',online?download+file:'../',online?'down':'play',online?'下载离线包':'在线试玩');
 $('#info').textContent=info;
 $('#help').textContent=help;
 $('.guide details').open=false;
 $('.guide summary').textContent=online?'仅限页面内互动，无悬浮或定时问候':os==='windows'?'安装与兼容说明':os==='mac'?'未经 Apple 公证 · 尚未真机测试':'依赖与运行说明 · 尚未真机测试';
}
buttons.forEach(b=>b.onclick=()=>choose(b.dataset.os));
const platform=navigator.userAgentData?.platform||navigator.platform||'';
const mobile=/iPhone|iPad|Android|Mobile/i.test(navigator.userAgent)||(/Mac/.test(platform)&&navigator.maxTouchPoints>1);
choose(mobile?'web':/Win/i.test(platform)?'windows':/Mac/i.test(platform)?'mac':/Linux/i.test(platform)?'linux':'web');
const forms=[...document.querySelectorAll('.forms button')];let index=0;
function show(k){
 index=k;
 const current=forms[k];
 forms.forEach((b,i)=>b.setAttribute('aria-pressed',String(i===k)));
 const pet=$('#friend');pet.src=current.firstChild.src;
 pet.alt=$('#pose').textContent=current.dataset.name;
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
const draw=()=>night($('#sky'));
draw();let resize;addEventListener('resize',()=>{clearTimeout(resize);resize=setTimeout(draw,80)});
