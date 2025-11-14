using System.Collections.ObjectModel;
using System.Text.Json;
using ExercisesApp.Models;

namespace ExercisesApp.ViewModels;

public class Exercise3ViewModel : BaseViewModel
{
    public ObservableCollection<RectInfo> Rects { get; } = new();

    // HTML for the WebView (bound from XAML)
    public string Html => BuildHtml();

    // Called by the page when JS sends updated rectangles (json)
    public void SyncFromJson(string json)
    {
        try
        {
            var list = JsonSerializer.Deserialize<List<RectInfo>>(json) ?? new();
            for (int i = 0; i < list.Count; i++)
                list[i].Id = i + 1;

            Rects.Clear();
            foreach (var r in list)
                Rects.Add(r);
        }
        catch
        {
            // ignore malformed payloads
        }
    }

    private string BuildHtml() => @"
<!doctype html><html><head><meta charset='utf-8'>
<meta name='viewport' content='width=device-width, initial-scale=1'>
<style>
  html,body{
    margin:0;
    background:#0F172A;
    color:#fff;
    font-family:system-ui,Segoe UI,Roboto;
    user-select:none;
  }
  #wrap{padding:0;margin:0}
  #canvas{
    display:block;
    box-shadow:0 10px 30px rgba(0,0,0,.35);
    background:#111827;
    max-width:100%;
    height:auto;
    touch-action:none;
    cursor:default;
  }
  .cursor-move  { cursor:move; }
  .cursor-resize{ cursor:nwse-resize; }
  .cursor-cross { cursor:crosshair; }
</style></head>
<body>
  <div id='wrap'><canvas id='canvas'></canvas></div>
<script>
(function(){
  const imgUrl='https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?q=80&w=1200&auto=format&fit=crop';
  const canvas=document.getElementById('canvas');
  const ctx=canvas.getContext('2d');
  const img=new Image(); img.crossOrigin='anonymous'; img.src=imgUrl;

  const rects=[];
  let creating=false, dragging=false, resizing=false;
  let active=-1, handle=-1, off={x:0,y:0};
  const HANDLE=12;
  const HIT_PAD=6;

  function size(){
    const parentWidth = canvas.parentElement.clientWidth;
    const r = img.width / img.height || 1.777;
    const w = Math.max(1, Math.floor(parentWidth));
    const h = Math.max(1, Math.floor(w / r));
    canvas.width  = w;
    canvas.height = h;
  }

  function corners(r){ return [
    {x:r.x,        y:r.y},
    {x:r.x+r.w,    y:r.y},
    {x:r.x+r.w,    y:r.y+r.h},
    {x:r.x,        y:r.y+r.h}
  ];}

  function draw(){
    ctx.clearRect(0,0,canvas.width,canvas.height);
    ctx.drawImage(img,0,0,canvas.width,canvas.height);
    rects.forEach((r,i)=>{
      ctx.save();
      ctx.strokeStyle = i===active ? '#5B6DFF' : '#22d3ee';
      ctx.lineWidth = 2;
      ctx.strokeRect(r.x,r.y,r.w,r.h);
      corners(r).forEach(h=>{
        ctx.strokeRect(h.x-HANDLE/2, h.y-HANDLE/2, HANDLE, HANDLE);
      });
      ctx.restore();
    });
  }

  function hitRect(x,y){
    for(let i=rects.length-1;i>=0;i--){
      const r=rects[i];
      if(x>=r.x-HIT_PAD && x<=r.x+r.w+HIT_PAD &&
         y>=r.y-HIT_PAD && y<=r.y+r.h+HIT_PAD)
        return i;
    }
    return -1;
  }

  function hitHandle(x,y){
    if(active<0) return -1;
    const hs=corners(rects[active]);
    for(let i=0;i<4;i++){
      const h=hs[i];
      if(Math.abs(x-h.x)<=HANDLE/2+HIT_PAD &&
         Math.abs(y-h.y)<=HANDLE/2+HIT_PAD)
        return i;
    }
    return -1;
  }

  function bringToTop(i){
    if(i<0 || i>=rects.length) return;
    const r=rects.splice(i,1)[0];
    rects.push(r);
    active = rects.length-1;
  }

  let sendPending=false;
  function send(){
    if(sendPending) return; sendPending=true;
    setTimeout(()=>{
      const payload=JSON.stringify(rects.map(r=>({
        X:r.x,
        Y:r.y,
        Width:r.w,
        Height:r.h
      })));
      if (window.chrome && window.chrome.webview && window.chrome.webview.postMessage){
        // Windows + WebView2
        window.chrome.webview.postMessage(payload);
      } else {
        // Android / others: custom scheme
        location.href='invoke://'+encodeURIComponent(payload);
      }
      sendPending=false;
    },50);
  }

  function setCursor(){
    if(resizing) { canvas.className='cursor-resize'; return; }
    if(dragging) { canvas.className='cursor-move';  return; }
    canvas.className='cursor-cross';
  }

  canvas.addEventListener('mousedown', e=>{
    e.preventDefault();
    const r=canvas.getBoundingClientRect();
    const x=e.clientX-r.left, y=e.clientY-r.top;

    const hitR = hitRect(x,y);
    if(hitR>=0){
      bringToTop(hitR);
      const hh=hitHandle(x,y);
      if(hh>=0){
        handle=hh; resizing=true; setCursor(); return;
      }
      dragging=true;
      const a=rects[active];
      off={x:x-a.x,y:y-a.y};
      setCursor(); return;
    }

    creating=true;
    active=rects.push({x:x,y:y,w:0,h:0})-1;
    draw(); send(); setCursor();
  });

  canvas.addEventListener('mousemove', e=>{
    const r=canvas.getBoundingClientRect();
    const x=e.clientX-r.left, y=e.clientY-r.top;

    if(creating){
      const a=rects[active]; a.w=x-a.x; a.h=y-a.y;
      draw(); send(); return;
    }
    if(dragging){
      const a=rects[active]; a.x=x-off.x; a.y=y-off.y;
      draw(); send(); return;
    }
    if(resizing){
      const a=rects[active];
      if(handle===0){ a.w+=a.x-x; a.h+=a.y-y; a.x=x; a.y=y; }
      if(handle===1){ a.w=x-a.x;  a.h+=a.y-y; a.y=y; }
      if(handle===2){ a.w=x-a.x;  a.h=y-a.y; }
      if(handle===3){ a.w+=a.x-x; a.h=y-a.y; a.x=x; }
      draw(); send(); return;
    }
  });

  function clamp(a){
    if(a.w<0){ a.x+=a.w; a.w=-a.w; }
    if(a.h<0){ a.y+=a.h; a.h=-a.h; }
    a.x=Math.max(0, Math.min(a.x, canvas.width-a.w));
    a.y=Math.max(0, Math.min(a.y, canvas.height-a.h));
  }

  function endInteraction(){
    const a=rects[active];
    if(a) clamp(a);
    creating=dragging=resizing=false;
    handle=-1; setCursor(); draw(); send();
  }

  canvas.addEventListener('mouseup',   endInteraction);
  canvas.addEventListener('mouseleave',endInteraction);
  window.addEventListener('blur',      endInteraction);

  window.addEventListener('resize', ()=>{ size(); draw(); send(); });
  img.onload = ()=>{ size(); draw(); send(); setCursor(); };

})();
</script></body></html>";
}
