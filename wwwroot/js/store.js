// Shared helpers + server API layer for Venue Craft (data now lives in SQL Server via the ASP.NET Core backend)
const $=id=>document.getElementById(id);
const esc=s=>String(s??'').replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/"/g,'&quot;');
const num=v=>+v||0,sum=(a,k)=>a.reduce((s,x)=>s+num(x[k]),0),inr=n=>'₹'+num(n).toLocaleString('en-IN');
const blank=n=>({id:Date.now(),name:n,sub:'Add a subtitle',date:'',venue:{w:30,h:20},budget:0,items:[],team:[],layout:[],guests:[],tasks:[],vendors:[],timeline:[]});
const fix=e=>{e.date=e.date||'';e.venue=e.venue||{w:30,h:20};e.vendors=e.vendors||[];e.timeline=e.timeline||[];e.layout=e.layout||[];e.layout.forEach(o=>{o.l=o.l??o.t;o.k=o.k??0;o.s=o.s??1;o.r=o.r??0});return e};

// JSON fetch wrapper -> {ok,status,data}
async function api(method,url,body){
  try{
    const r=await fetch(url,{method,credentials:'same-origin',headers:body?{'Content-Type':'application/json'}:{},body:body?JSON.stringify(body):undefined});
    let data=null;try{data=await r.json()}catch(e){}
    return{ok:r.ok,status:r.status,data};
  }catch(e){return{ok:false,status:0,data:{error:'Network error — changes not saved.'}}}
}

// Debounced, serialized saving (one request in flight at a time)
let _t=null,_busy=false,_dirty=false,_S=null,_onErr=null;
function pushState(S,onErr){_S=S;_onErr=onErr;_dirty=true;clearTimeout(_t);_t=setTimeout(_run,300)}
async function _run(){
  if(_busy||!_dirty||!_S)return;
  _busy=true;_dirty=false;
  const r=await api('PUT','/api/state',{events:_S.events});
  if(r.ok){const m=(r.data&&r.data.map)||{};_S.events.forEach(e=>{if(m[e.id])e.id=m[e.id]})}   // temp id -> database id
  else if(r.status==401)location.href='/Account/Login';
  else if(_onErr)_onErr((r.data&&r.data.error)||'Could not save changes');
  _busy=false;
  if(_dirty)_t=setTimeout(_run,50);
}
async function flushState(){clearTimeout(_t);while(_busy)await new Promise(r=>setTimeout(r,30));await _run()}
window.addEventListener('pagehide',()=>{if(_dirty&&_S&&!_busy)try{fetch('/api/state',{method:'PUT',keepalive:true,credentials:'same-origin',headers:{'Content-Type':'application/json'},body:JSON.stringify({events:_S.events})})}catch(e){}});
