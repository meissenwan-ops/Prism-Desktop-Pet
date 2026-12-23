function paint(c, i, im = imgs[0]) {
  if (im) {
    c.drawImage(im, i % 8 * 192, Math.floor(i / 8) * 208, 192, 208, 0, 0, 192, 208);
    return;
  }
  const preview = previews[form ? form + 2 : palette];
  if (preview.complete && preview.naturalWidth) c.drawImage(preview, 0, 0, 192, 208);
}
function splash(n){
 for(let i=0;i<n;i++)trail.push({x:x+size*(.2+Math.random()*.6),y:y+size*.74,r:2+Math.random()*6,t:now(),v:Math.random()*2-1});
 if(trail.length>64)trail.splice(0,trail.length-64)
}
function ball(c,u,v,r,a=1){
 c.save();c.globalAlpha=a;
 const g=c.createRadialGradient(u-.26*r,v-.35*r,r*.05,u,v,r);
 g.addColorStop(0,'#ffffffcc');g.addColorStop(.31,'#ffffff20');g.addColorStop(.72,'#a5dfff30');g.addColorStop(1,'#a8d8f5cc');
 c.beginPath();c.arc(u,v,r,0,Math.PI*2);c.fillStyle=g;c.fill();c.lineWidth=.8;c.strokeStyle='#ffffffb0';c.stroke();
 c.beginPath();c.arc(u-r*.32,v-r*.44,Math.max(.6,r*.15),0,Math.PI*2);c.fillStyle='#fff';c.fill();c.restore()
}
function bubbles(t,quiet){
 if(!native){
   const s=$('stars').getContext('2d');s.clearRect(0,0,innerWidth,innerHeight);
   for(let i=0;i<17;i++){
     const v=((t*.000045+i*.382)%1);
     ball(s,innerWidth*((i*.671+.19)%1)+Math.sin(t*.0009+i)*18,innerHeight*(1-v),4+(i*7%13),Math.sin(Math.PI*v)*.71)
   }
 }
 for(let i=0;i<5;i++){
   const f=(i*.246+t*.00023)%1;
   ball(ctx,(i%2?16:176)+Math.cos(t*.0017+i)*8,194-178*f,3+i%4,Math.sin(Math.PI*f)*.75)
 }
 const c=native?ctx:$('stars').getContext('2d');
 trail=trail.filter(p=>t-p.t<1050);
 for(const p of trail){let f=(t-p.t)/1050;
   if(native)ball(c,cap((p.x-x)*192/size+f*55*p.v,8,184),cap((p.y-y)*192/size-f*90,7,200),p.r*(1+f*.4),1-f);
   else ball(c,p.x+f*46*p.v,p.y-f*94,p.r*(1+f*.4),1-f)
 }
}
const detailed=document.createElement('canvas');
detailed.width=576;detailed.height=624;
const dc=detailed.getContext('2d',{willReadFrequently:true});
function warp(cx,cy,rx,ry,vx,vy,surface,scale){
 cx*=scale;cy*=scale;rx*=scale;ry*=scale;
 const left=Math.floor(cx-rx)-1,top=Math.floor(cy-ry)-1,w=Math.ceil(2*rx)+3,h=Math.ceil(2*ry)+3;
 const im=surface.getImageData(left,top,w,h),d=im.data,base=d.slice();
 for(let i=1;i<h-1;i++)for(let j=1;j<w-1;j++){
   const a=(j+left-cx)/rx,b=(i+top-cy)/ry,q=Math.min(1,1.45*(1-a*a-b*b));
   if(q<=0)continue;
   const u=cap(j-q*vx*rx*.34,0,w-1.01),v=cap(i-q*vy*ry*.28,0,h-1.01);
   const ix=Math.floor(u),iy=Math.floor(v),off=(iy*w+ix)*4,f=u-ix,g=v-iy;
   for(let k=0;k<3;k++){
    const n=off+k;
    d[4*(i*w+j)+k]=((1-f)*base[n]+f*base[n+4])*(1-g)+((1-f)*base[n+4*w]+f*base[n+4*w+4])*g
   }
 }
 surface.putImageData(im,left,top)
}
const sockets=[
 [70,134,122,134,10.7,11.2],[69,129,122,129,11.6,11.5],[68.6,130.6,122.4,130.5,11.8,11.4],
 [57.5,140,82.5,129.8,5.8,3.9],[58,139.7,83.3,128.8,6.6,5.3],[81,115,108,115,12.8,12.8]
];
function look(i,dt,intensity,sharp){
 const [a,b,c,d,w,h]=sockets[i];
 const dx=(mouseX-x)*192/size-(a+c)/2,dy=(mouseY-y)*192/size-(b+d)/2;
 const dist=Math.hypot(dx,dy,54),p=1-Math.exp(-dt/70);
 lookX+=(dx/dist*intensity-lookX)*p;lookY+=(dy/dist*intensity-lookY)*p;
 const target=sharp?dc:rc,scale=sharp?3:1;
 warp(a,b,w,h,lookX,lookY,target,scale);warp(c,d,w,h,lookX,lookY,target,scale)
}
const spring=[];
function springColor(t){
 if(!spring.length){
   for(let i=0;i<6;i++){rc.clearRect(0,0,192,208);paint(rc,i);spring.push(rc.getImageData(0,0,192,208))}
   spring.push(rc.createImageData(192,208))
 }
 const phase=(t/2400)%6,j=Math.floor(phase),w=phase-j,u=w*w*(3-2*w);
 const a=spring[j].data,b=spring[(j+1)%6].data,o=spring[6].data,src=spring[0].data;
 for(let i=0;i<o.length;i+=4){
   o[i+3]=src[i+3];
   if(a[i+3]>210&&b[i+3]>210&&src[i+3]>210){
    for(let k=i;k<i+3;k++)o[k]=a[k]+(b[k]-a[k])*u
   }else{o[i]=src[i];o[i+1]=src[i+1];o[i+2]=src[i+2]}
 }
 rc.putImageData(spring[6],0,0)
}
function draw(t){
 const dt=Math.min(55,Math.max(0,t-prior));prior=t;
 physics(t,dt);
 let quiet=held?0:t-at;
 if(form&&quiet>90000&&menu.hidden){form=3;change();quiet=0}
 const dragon=form===1||form===2;
 let elapsed=t-acted;
 if(action&&elapsed>(dragon&&action===1?1080:action===1?336:540))action=0;
 const jump=action===2?Math.sin(Math.PI*cap(elapsed/540,0,1)):0;
 let id=0,offset=1.65*Math.sin(t*.0027),scale=1+.006*Math.sin(t*.003),iris=-1,turn=false,flow=false;
 const dragging=held?.drag&&!held.spin;
 rc.clearRect(0,0,192,208);
 ctx.setTransform(3,0,0,3,0,0);ctx.clearRect(0,0,192,208);
 bubbles(t,quiet);
 if(dragon){
   const phase=quiet%4250;
   const pose=action===1?2:quiet>=23000?1:quiet>=19000?3:phase>4130?1:phase>4070?3:0;
   id=144+(form-1)*4+pose;
   if(!pose)iris=form+2;
   offset-=jump*21;
   if(action===1)offset-=Math.sin(Math.PI*elapsed/1080)*4
 }else if(form===3){
   if(t-auto<2400){const s=(t-auto)/2400;swirl=96*(s*s*(3-2*s));turn=true}
   else if(held?.spin||t-spun<3000)turn=true;
   else if(t-spun<3520){
     const p=(t-spun-3000)/520;
     const a=((swirl%96)+144)%96-48;
     id=Math.round(a*(1-p*p*(3-2*p))+96)%96;turn=true
   }else swirl=0;
   if(turn){if(held?.spin||t-spun<3000||t-auto<2400)id=(Math.round(swirl)%96+96)%96}
   else{
    const pose=action===1?2:jump>.13||dragging?3:quiet%4200>4060?1:0;
    id=152+pose;if(!pose)iris=5
   }
   offset-=jump*25
 }else{
   id=palette*48;
   if(dragging)id+=held.dir*8+Math.floor((t-held.time)/80)%8;
   else if(action===1){id+=24+Math.floor(elapsed/84)%4;offset-=Math.sin(Math.PI*elapsed/336)*5}
   else if(action===2){id+=32+Math.min(4,Math.floor(elapsed/108));offset-=jump*43}
   else if(quiet%600000>180000&&quiet%600000<181152)id+=40+Math.floor((quiet%600000-180000)/192);
   else if(quiet%600000>200000&&quiet%600000<202800){
     const k=[28,29,30,31,37,38,30,29][Math.floor((quiet%600000-200000)/350)];id+=k
   }
   else if(palette===1&&t%4300>=4050)id+=1+Math.floor((t%4300-4050)/50);
   else{iris=palette;flow=palette===0}
 }
 // Keep movement in logical coordinates and use the original art for
 // recurring poses. The small action sheet is also the slow-network fallback.
 const tile=turn ? -1 : id===0?0:id===48?1:id===96?2:id===152?3:
   id>=144 && id<152 ? id-140 : -1;
 let sharp=false;
 if(turn && imgs[1]){
   dc.clearRect(0,0,576,624);
   dc.drawImage(imgs[1],id%8*384,Math.floor(id/8)*416,384,416,0,0,576,624);
   sharp=true;
 }else if(tile>=0 && imgs[2]){
   dc.clearRect(0,0,576,624);
   dc.drawImage(imgs[2],tile%4*576,Math.floor(tile/4)*624,576,624,0,0,576,624);
   if(flow && imgs[0]){
     springColor(t);
     dc.globalCompositeOperation='color';
     dc.drawImage(raw,0,0,576,624);
     dc.globalCompositeOperation='destination-in';
     dc.drawImage(imgs[2],0,0,576,624,0,0,576,624);
     dc.globalCompositeOperation='source-over';
   }
   sharp=true;
 }else if(flow && imgs[0])springColor(t);
 else if(turn)paint(rc,152);
 else paint(rc,id);
 if(iris>=0)look(iris,dt,dragon?cap((19000-quiet)/1900,0,1):1,sharp);
 if(hovering)offset+=5+4*Math.sin(t*.0028);
 if(edge>=0&&t-edge>=1000)scale=1.04;
 if(t-landed<170)scale-=.072*Math.sin((t-landed)*Math.PI/170);
 ctx.save();ctx.translate(96,200+offset);ctx.scale(scale,scale);ctx.drawImage(sharp?detailed:raw,-96,-200,192,208);ctx.restore();
 if(dragon&&quiet>=23000){
   const f=((quiet-23000)%4100)/2700;
   if(f<1)ball(ctx,72-17*f,149+offset-30*f,2+f*10,Math.sin(f*Math.PI))
 }
 requestAnimationFrame(draw)
}
