// Dashboard logic: overview, blueprint, budget, vendors, roles, guests, timeline, tasks
let ME={name:'?'},S=null,ev=0,tab='overview',sel=-1,Q={},F={g:'All',t:'All'};
const E=()=>S.events[ev],save=()=>pushState(S,m=>toast(m,null,true));
const PAL=['#c9705c','#d9a78f','#7d8a6a','#6f7f62','#e08a00','#e3b09d','#b8956a'];
const ico={Stage:'🎤',Table:'🍽️',Stall:'🏪',Seating:'💺','AV Booth':'🎛️'},col={Stage:'#c9705c',Table:'#a9533a',Stall:'#7d8a6a',Seating:'#6f7f62','AV Booth':'#e08a00'};
function toast(m,undo,err){const t=document.createElement('div');t.className='toast'+(err?' err':'');t.append(m);if(undo){const b=document.createElement('button');b.textContent='Undo';b.onclick=()=>{undo();t.remove()};t.append(b)}$('toasts').append(t);setTimeout(()=>t.remove(),undo?5000:2500)}
const bad=m=>{toast(m,null,true);return false};
const okPh=p=>{const d=p.replace(/\D/g,'');return d.length>=10&&d.length<=13};
const empty=(i,t)=>`<div class="empty"><div style="font-size:2rem">${i}</div>${t}</div>`;
const add=(k,o,m)=>{E()[k].push(o);save();render();toast(m||'Added')};
const del=(k,i)=>{const o=E()[k].splice(i,1)[0];save();render();toast('Deleted',()=>{E()[k].splice(i,0,o);save();render()})};
const up=(k,i,f,v)=>{E()[k][i][f]=['e','a','q','k'].includes(f)?Math.max(0,num(v)):v;save();render()};
const upP=(k,i,v)=>{if(v&&!okPh(v)){toast('Enter a valid phone number (10+ digits)',null,true);render();return}up(k,i,'p',v)};
const val=id=>$(id).value.trim();
const addB=()=>{const d=val('bd');if(!d)return bad('Enter an item description');if(num($('be').value)<0||num($('ba').value)<0)return bad('Amounts cannot be negative');add('items',{d,c:val('bc')||'General',e:num($('be').value),a:num($('ba').value)},'Expense added')};
const addR=()=>{const r=val('rr'),p=val('rp');if(!r)return bad('Enter a role name');if(p&&!okPh(p))return bad('Enter a valid phone number (10+ digits)');add('team',{r,n:val('rn'),p})};
const addV=()=>{const n=val('vn'),p=val('vp');if(!n)return bad('Enter the vendor name');if(p&&!okPh(p))return bad('Enter a valid phone number (10+ digits)');add('vendors',{n,c:val('vc')||'General',p,q:num($('vq').value),r:0},'Vendor added')};
const addT=()=>{const t=val('tt');if(!t)return bad('Enter a task title');add('tasks',{t,due:$('td').value,done:false})};
const addTL=()=>{const t=$('tlt').value,a=val('tla');if(!t||!a)return bad('Enter a time and an activity');add('timeline',{t,a})};
const addG=()=>{const l=$('gl').value.split('\n').map(s=>s.trim()).filter(Boolean);if(!l.length)return bad('Paste at least one guest name');l.forEach(n=>E().guests.push({n,s:'Invited'}));save();render();toast(l.length+' guest(s) imported')};
const newEv=()=>{S.events.push(blank('New Event'));ev=S.events.length-1;sel=-1;save();render();toast('New event created')};
const inp=(id,ph,t='text')=>`<input id="${id}" type="${t}" class="auth-input" placeholder="${ph}">`;
const srch=(k,ph)=>`<input class="auth-input" style="flex:2" placeholder="🔍 ${ph}" value="${esc(Q[k]||'')}" oninput="Q['${k}']=this.value;$('lst').innerHTML=L['${k}'](E())">`;
const q=k=>(Q[k]||'').toLowerCase();
const spent=e=>e.items.reduce((s,i)=>s+(num(i.a)||num(i.e)),0);
const alertB=e=>{if(!e.budget)return'';const sp=spent(e),p=sp/e.budget*100;return p>=100?`<div class="alert bad">⚠️ Over budget by ${inr(sp-e.budget)} (${Math.round(p)}% used)</div>`:p>=80?`<div class="alert warn">⚠️ ${Math.round(p)}% of the budget is used — only ${inr(e.budget-sp)} left</div>`:''};
const cd=e=>{if(!e.date)return['—','Set the event date below'];const d=Math.round((new Date(e.date+'T00:00:00')-new Date(new Date().toDateString()))/864e5);return d>0?[d+' days','to go']:d==0?['Today!','Event day']:[Math.abs(d)+' days','since the event']};
const ring=p=>`<svg viewBox="0 0 42 42" width="150" height="150"><circle cx="21" cy="21" r="15.9155" fill="none" stroke="rgba(128,128,160,.25)" stroke-width="5"/><circle cx="21" cy="21" r="15.9155" fill="none" stroke="#c9705c" stroke-width="5" stroke-linecap="round" stroke-dasharray="${p} ${100-p}" stroke-dashoffset="25"/><text x="21" y="23" text-anchor="middle" font-size="7" fill="currentColor">${p}%</text></svg>`;
const donut=e=>{const cs={};e.items.forEach(i=>{cs[i.c]=(cs[i.c]||0)+(num(i.a)||num(i.e))});const en=Object.entries(cs),tot=en.reduce((s,x)=>s+x[1],0);if(!tot)return empty('🍩','Add expenses to see the spending chart');let c=0;
return `<div class="row"><svg viewBox="0 0 42 42" width="150" height="150">${en.map(([n,v],i)=>{const p=v/tot*100,s=`<circle cx="21" cy="21" r="15.9155" fill="none" stroke="${PAL[i%7]}" stroke-width="6" stroke-dasharray="${p} ${100-p}" stroke-dashoffset="${25-c}"/>`;c+=p;return s}).join('')}</svg><div>${en.map(([n,v],i)=>`<div><span style="color:${PAL[i%7]}">●</span> ${esc(n)} — ${inr(v)}</div>`).join('')}</div></div>`};
const stars=(k,i,r)=>`<span class="stars">${[1,2,3,4,5].map(n=>`<span class="${n<=r?'on':''}" onclick="up('${k}',${i},'r',${n})">★</span>`).join('')}</span>`;
const wa=(p,n,e,r)=>p&&okPh(p)?`<a class="btn-secondary" style="text-decoration:none" target="_blank" href="https://wa.me/${p.replace(/\D/g,'')}?text=${encodeURIComponent('Hi '+n+', update for '+e.name+(r?' ('+r+')':''))}">WhatsApp</a>`:'';
const ed=(k,i,f,v,t='text',w='')=>`<input class="ti ed" type="${t}" ${w?`style="width:${w}"`:''} value="${esc(v)}" onchange="up('${k}',${i},'${f}',this.value)">`;
const L={
budget:e=>{const r=e.items.map((i,n)=>[i,n]).filter(([i])=>!q('budget')||(i.d+' '+i.c).toLowerCase().includes(q('budget')));
return `<table class="glass-table"><thead><tr><th>Item</th><th>Category</th><th>Est. (₹)</th><th>Actual (₹)</th><th></th></tr></thead><tbody>${r.map(([i,n])=>`<tr><td>${ed('items',n,'d',i.d)}</td><td>${ed('items',n,'c',i.c)}</td><td>${ed('items',n,'e',i.e,'number','90px')}</td><td><input class="ti ed" type="number" style="width:90px" value="${i.a||''}" placeholder="--" onchange="up('items',${n},'a',this.value)"></td><td><button class="btn-secondary" onclick="del('items',${n})">✕</button></td></tr>`).join('')}</tbody></table>${r.length?'':empty('💸','No expenses found')}`},
vendors:e=>{const r=e.vendors.map((v,n)=>[v,n]).filter(([v])=>!q('vendors')||(v.n+' '+v.c).toLowerCase().includes(q('vendors')));
return `<table class="glass-table"><thead><tr><th>Vendor</th><th>Category</th><th>Phone</th><th>Quote (₹)</th><th>Rating</th><th></th></tr></thead><tbody>${r.map(([v,n])=>`<tr><td>${ed('vendors',n,'n',v.n)}</td><td>${ed('vendors',n,'c',v.c)}</td><td><input class="ti ed" value="${esc(v.p)}" placeholder="Phone" onchange="upP('vendors',${n},this.value)"></td><td>${ed('vendors',n,'q',v.q,'number','90px')}</td><td>${stars('vendors',n,v.r)}</td><td style="white-space:nowrap">${wa(v.p,v.n,e)} ${v.p&&okPh(v.p)?`<a class="btn-secondary" style="text-decoration:none" href="tel:${esc(v.p.replace(/[^\d+]/g,''))}">📞</a>`:''} <button class="btn-secondary" onclick="del('vendors',${n})">✕</button></td></tr>`).join('')}</tbody></table>${r.length?'':empty('🤝','No vendors found')}`},
guests:e=>{const r=e.guests.map((g,n)=>[g,n]).filter(([g])=>(F.g=='All'||g.s==F.g)&&(!q('guests')||g.n.toLowerCase().includes(q('guests'))));
return `<table class="glass-table"><tbody>${r.map(([g,n])=>`<tr><td>${ed('guests',n,'n',g.n)}</td><td><select class="auth-input" style="margin:0" onchange="up('guests',${n},'s',this.value)">${['Invited','Confirmed','Declined'].map(s=>`<option ${s==g.s?'selected':''}>${s}</option>`).join('')}</select></td><td><button class="btn-secondary" onclick="del('guests',${n})">✕</button></td></tr>`).join('')}</tbody></table>${r.length?'':empty('🎟️','No guests found')}`},
tasks:e=>{const td=new Date().toISOString().slice(0,10),late=t=>!t.done&&t.due&&t.due<td;
const r=e.tasks.map((t,n)=>[t,n]).filter(([t])=>(F.t=='All'||(F.t=='Done'&&t.done)||(F.t=='Pending'&&!t.done)||(F.t=='Overdue'&&late(t)))&&(!q('tasks')||t.t.toLowerCase().includes(q('tasks'))));
return `<ul class="role-list">${r.map(([t,n])=>`<li class="role-item glass-card"><label style="display:flex;gap:10px;align-items:center;flex:1"><input type="checkbox" ${t.done?'checked':''} onchange="up('tasks',${n},'done',this.checked)"><input class="ti ed" style="${t.done?'text-decoration:line-through;opacity:.6':''}" value="${esc(t.t)}" onchange="up('tasks',${n},'t',this.value)"></label><input class="ti ${late(t)?'late':''}" type="date" value="${t.due}" onchange="up('tasks',${n},'due',this.value)">${late(t)?'<span class="late">Overdue</span>':''}<button class="btn-secondary" onclick="del('tasks',${n})">✕</button></li>`).join('')}</ul>${r.length?'':empty('✅','No tasks found')}`}};
const T={
overview:e=>{const pend=e.team.filter(t=>!t.n).length,dn=e.tasks.filter(t=>t.done).length,p=e.tasks.length?Math.round(dn/e.tasks.length*100):0,c=cd(e),seats=sum(e.layout,'k');
const card=(h,v,s)=>`<div class="glass-card stat-card"><h3>${h}</h3><h2>${v}</h2><p>${s}</p></div>`;
return `${alertB(e)}<div class="dash-grid">${card('Total Budget',inr(e.budget),`<span class="text-highlight">${e.budget?Math.round(sum(e.items,'e')/e.budget*100):0}% Allocated</span>`)}
${card('Event Countdown',c[0],c[1])}${card('Team Members',e.team.length,`<span style="color:var(--primary-blue)">${pend} Pending Roles</span>`)}
${card('Venue Layout',e.layout.length+' items',seats+' seats planned')}${card('Guests',e.guests.length,e.guests.filter(g=>g.s=='Confirmed').length+' confirmed')}${card('Vendors',e.vendors.length,inr(sum(e.vendors,'q'))+' in quotes')}</div>
<div class="dash-grid" style="margin-top:20px"><div class="glass-card stat-card"><h3>Spending by category</h3>${donut(e)}</div><div class="glass-card stat-card"><h3>Task progress</h3><div class="row">${ring(p)}<div>${dn} of ${e.tasks.length} done</div></div></div></div>
<div class="glass-card workspace-card" style="margin-top:20px;min-height:0"><div class="row"><label>Total budget (₹)<input type="number" min="0" class="auth-input" value="${e.budget}" onchange="E().budget=Math.max(0,num(this.value));save();render()"></label><label>Event date<input type="date" class="auth-input" value="${e.date}" onchange="E().date=this.value;save();render()"></label></div></div>`},
blueprint:e=>`<div class="glass-card workspace-card"><h2>Interactive Venue Blueprint</h2><p class="auth-subtitle" id="bpinfo"></p>
<div class="row"><label>Width (m)<input type="number" min="5" class="auth-input" value="${e.venue.w}" onchange="E().venue.w=Math.max(5,num(this.value));save();render()"></label><label>Length (m)<input type="number" min="5" class="auth-input" value="${e.venue.h}" onchange="E().venue.h=Math.max(5,num(this.value));save();render()"></label></div>
<div class="row">${Object.keys(ico).map(t=>`<button class="btn-secondary" onclick="addBP('${t}')">+ ${t}</button>`).join('')}<button class="btn-secondary" onclick="E().layout=[];sel=-1;save();initBP();bpTool()">Clear</button></div>
<div id="bptool" class="row"></div><div id="bp" class="bpc" style="aspect-ratio:${e.venue.w}/${e.venue.h}"></div></div>`,
budget:e=>{const est=sum(e.items,'e'),act=sum(e.items,'a'),m=Math.max(1,...e.items.map(i=>Math.max(i.e,i.a)));
const cs=[...new Set(e.items.map(i=>i.c))].map(c=>{const l=e.items.filter(i=>i.c==c);return{c,e:sum(l,'e'),a:sum(l,'a')}}),mx=Math.max(1,...cs.flatMap(x=>[x.e,x.a]));
const chart=cs.length?`<svg viewBox="0 0 600 ${cs.length*48+24}" style="width:100%;margin-top:14px">`+cs.map((x,i)=>`<text x="0" y="${i*48+20}" fill="currentColor" opacity=".7" font-size="12">${esc(x.c)}</text><rect x="140" y="${i*48+6}" width="${Math.max(2,x.e/mx*400)}" height="15" rx="4" fill="#c9705c"/><rect x="140" y="${i*48+25}" width="${Math.max(2,x.a/mx*400)}" height="15" rx="4" fill="#a9533a"/>`).join('')+`<text x="140" y="${cs.length*48+16}" fill="#c9705c" font-size="11">■ Estimated</text><text x="230" y="${cs.length*48+16}" fill="#a9533a" font-size="11">■ Actual</text></svg>`:'';
return `<div class="glass-card workspace-card"><h2>Budget Diary</h2><p class="auth-subtitle">Estimated ${inr(est)} • Actual ${inr(act)} • Remaining <b class="${e.budget-spent(e)<0?'late':'text-highlight'}">${inr(e.budget-spent(e))}</b></p>${alertB(e)}
<div class="row">${inp('bd','Item')}${inp('bc','Category')}${inp('be','Estimated','number')}${inp('ba','Actual','number')}<button class="btn-primary" style="padding:8px 16px" onclick="addB()">Add</button></div>
<div class="row">${srch('budget','Search expenses')}</div><div id="lst" style="overflow-x:auto">${L.budget(e)}</div>${chart}</div>`},
vendors:e=>`<div class="glass-card workspace-card"><h2>Vendor Directory</h2><p class="auth-subtitle">${e.vendors.length} vendors • ${inr(sum(e.vendors,'q'))} in quotes</p>
<div class="row">${inp('vn','Vendor name')}${inp('vc','Category')}${inp('vp','Phone')}${inp('vq','Quote (₹)','number')}<button class="btn-primary" style="padding:8px 16px" onclick="addV()">Add</button></div>
<div class="row">${srch('vendors','Search vendors')}</div><div id="lst" style="overflow-x:auto">${L.vendors(e)}</div></div>`,
roles:e=>`<div class="glass-card workspace-card"><h2>Role Allocation</h2>
<div class="row">${inp('rr','Role (e.g. Stage Manager)')}${inp('rn','Name')}${inp('rp','WhatsApp number')}<button class="btn-primary" style="padding:8px 16px" onclick="addR()">Add</button></div>
<ul class="role-list">${e.team.map((t,i)=>`<li class="role-item glass-card"><div><h4>${esc(t.r)}</h4><div class="row" style="margin:6px 0 0"><input class="ti ed" style="width:140px" value="${esc(t.n)}" placeholder="Unassigned" onchange="up('team',${i},'n',this.value)"><input class="ti ed" style="width:130px" value="${esc(t.p)}" placeholder="Phone" onchange="upP('team',${i},this.value)"></div></div>
<div class="row" style="margin:0">${t.n&&t.p?wa(t.p,t.n,e,t.r):'<span class="auth-subtitle">Add name + phone</span>'}<button class="btn-secondary" onclick="del('team',${i})">✕</button></div></li>`).join('')}</ul>${e.team.length?'':empty('👥','No roles yet — add your first one')}</div>`,
guests:e=>`<div class="glass-card workspace-card"><h2>Guest List & RSVP</h2><p class="auth-subtitle">${e.guests.filter(g=>g.s=='Confirmed').length} confirmed • ${e.guests.filter(g=>g.s=='Declined').length} declined • ${e.guests.length} total</p>
<textarea id="gl" class="auth-input" rows="3" placeholder="Paste guest names, one per line (bulk import)"></textarea><button class="btn-primary" style="padding:8px 16px" onclick="addG()">Import guests</button>
<div class="row" style="margin-top:14px">${srch('guests','Search guests')}<select class="auth-input" onchange="F.g=this.value;$('lst').innerHTML=L.guests(E())">${['All','Invited','Confirmed','Declined'].map(s=>`<option ${s==F.g?'selected':''}>${s}</option>`).join('')}</select></div><div id="lst" style="overflow-x:auto">${L.guests(e)}</div></div>`,
timeline:e=>{const r=e.timeline.map((x,i)=>[x,i]).sort((a,b)=>a[0].t.localeCompare(b[0].t));
return `<div class="glass-card workspace-card"><h2>Event Timeline</h2><p class="auth-subtitle">Run-of-show for the day</p><div class="row">${inp('tlt','','time')}${inp('tla','Activity (e.g. Registration opens)')}<button class="btn-primary" style="padding:8px 16px" onclick="addTL()">Add</button></div>
<ul class="role-list tl">${r.map(([x,i])=>`<li class="role-item glass-card"><input class="ti ed" type="time" style="width:110px;flex:none" value="${x.t}" onchange="up('timeline',${i},'t',this.value)"><input class="ti ed" value="${esc(x.a)}" onchange="up('timeline',${i},'a',this.value)"><button class="btn-secondary" onclick="del('timeline',${i})">✕</button></li>`).join('')}</ul>${r.length?'':empty('🕒','No schedule yet — add the first activity')}</div>`},
tasks:e=>{const dn=e.tasks.filter(t=>t.done).length,p=e.tasks.length?Math.round(dn/e.tasks.length*100):0;
return `<div class="glass-card workspace-card"><h2>Tasks & Deadlines</h2><div class="bar"><i style="width:${p}%"></i></div><p class="auth-subtitle">${p}% complete</p>
<div class="row">${inp('tt','New task')}${inp('td','','date')}<button class="btn-primary" style="padding:8px 16px" onclick="addT()">Add</button></div>
<div class="row">${srch('tasks','Search tasks')}<select class="auth-input" onchange="F.t=this.value;$('lst').innerHTML=L.tasks(E())">${['All','Pending','Done','Overdue'].map(s=>`<option ${s==F.t?'selected':''}>${s}</option>`).join('')}</select></div><div id="lst">${L.tasks(e)}</div></div>`}};
function render(){const e=E(),M=[['overview','📊 Overview'],['blueprint','🗺️ Venue Blueprint'],['budget','💰 Budget Diary'],['vendors','🤝 Vendors'],['roles','👥 Role Allocation'],['guests','🎟️ Guests & RSVP'],['timeline','🕒 Timeline'],['tasks','✅ Tasks']];
$('d_av').textContent=ME.name[0];$('d_un').textContent=ME.name;
$('d_sel').innerHTML=S.events.map((x,i)=>`<option value="${i}" ${i==ev?'selected':''}>${esc(x.name)}</option>`).join('');
$('d_en').value=e.name;$('d_es').value=e.sub;
$('d_menu').innerHTML=M.map(([k,l])=>`<button class="menu-btn ${k==tab?'active':''}" onclick="tab='${k}';sel=-1;document.body.classList.remove('menu-open');render()">${l}</button>`).join('');
$('d_tab').innerHTML=T[tab](e);if(tab=='blueprint'){initBP();bpTool()}}
function bpMeta(){const e=E();$('bpinfo').textContent=`Venue ${e.venue.w}m × ${e.venue.h}m • ${e.layout.length} items • ${sum(e.layout,'k')} seats planned. Drag items; select one to rename, resize or rotate.`}
function bpTool(){const o=E().layout[sel],t=$('bptool');if(!o){t.innerHTML='<span class="auth-subtitle">Select an item on the canvas to edit it.</span>';return}
t.innerHTML=`<input class="auth-input" style="flex:2" value="${esc(o.l)}" placeholder="Label" oninput="E().layout[sel].l=this.value;save();initBP()"><input class="auth-input" type="number" min="0" value="${o.k}" title="Seats" placeholder="Seats" oninput="E().layout[sel].k=Math.max(0,num(this.value));save();initBP()">
<button class="btn-secondary" onclick="bpAct('-')">−</button><button class="btn-secondary" onclick="bpAct('+')">＋</button><button class="btn-secondary" onclick="bpAct('r')">⟳</button><button class="btn-secondary" onclick="bpAct('x')">✕</button>`}
function bpAct(a){const L2=E().layout,o=L2[sel];if(!o)return;if(a=='+')o.s=Math.min(3,+(o.s+.2).toFixed(1));if(a=='-')o.s=Math.max(.6,+(o.s-.2).toFixed(1));if(a=='r')o.r=(o.r+45)%360;if(a=='x'){L2.splice(sel,1);sel=-1}save();initBP();bpTool()}
function addBP(t){const L2=E().layout,n=L2.filter(o=>o.t==t).length+1;L2.push({t,x:10+Math.random()*60,y:10+Math.random()*60,l:t+' '+n,k:t=='Table'?8:t=='Seating'?20:0,s:1,r:0});sel=L2.length-1;save();initBP();bpTool()}
function initBP(){const b=$('bp');b.innerHTML='';bpMeta();const mark=()=>[...b.children].forEach((c,j)=>c.classList.toggle('sel',j==sel));
b.onpointerdown=p=>{if(p.target===b){sel=-1;mark();bpTool()}};
E().layout.forEach((o,i)=>{const d=document.createElement('div');d.className='bpi'+(i==sel?' sel':'');d.textContent=ico[o.t]+' '+o.l+(o.k?' · '+o.k+' seats':'');
d.style.cssText=`left:${o.x}%;top:${o.y}%;background:${col[o.t]};font-size:${.85*o.s}rem;padding:${8*o.s}px ${12*o.s}px;transform:rotate(${o.r}deg)`;
d.onpointerdown=p=>{d.setPointerCapture(p.pointerId);if(sel!=i){sel=i;mark();bpTool()}const r=b.getBoundingClientRect();
const mv=m=>{o.x=Math.max(0,Math.min(88,(m.clientX-r.left)/r.width*100-5));o.y=Math.max(0,Math.min(88,(m.clientY-r.top)/r.height*100-5));d.style.left=o.x+'%';d.style.top=o.y+'%'};
const u=()=>{d.removeEventListener('pointermove',mv);d.removeEventListener('pointerup',u);save()};d.addEventListener('pointermove',mv);d.addEventListener('pointerup',u)};b.appendChild(d)})}
function printReport(){const e=E(),t=(h,r)=>r.length?`<table><thead><tr>${h.map(x=>`<th>${x}</th>`).join('')}</tr></thead><tbody>${r.map(x=>`<tr>${x.map(c=>`<td>${esc(c)}</td>`).join('')}</tr>`).join('')}</tbody></table>`:'<p>—</p>';
$('print_area').innerHTML=`<h1>${esc(e.name)} — Event Report</h1><p>${esc(e.sub)} • Date: ${e.date||'TBD'} • Venue ${e.venue.w}m × ${e.venue.h}m • Generated ${new Date().toLocaleDateString()}</p>
<h2>Budget</h2><p>Total ${inr(e.budget)} • Estimated ${inr(sum(e.items,'e'))} • Actual ${inr(sum(e.items,'a'))} • Remaining ${inr(e.budget-spent(e))}</p>${t(['Item','Category','Estimated','Actual'],e.items.map(i=>[i.d,i.c,inr(i.e),i.a?inr(i.a):'--']))}
<h2>Vendors</h2>${t(['Vendor','Category','Phone','Quote','Rating'],e.vendors.map(v=>[v.n,v.c,v.p,inr(v.q),'★'.repeat(v.r)||'-']))}
<h2>Team</h2>${t(['Role','Name','Phone'],e.team.map(x=>[x.r,x.n||'Unassigned',x.p]))}
<h2>Guests (${e.guests.length})</h2>${t(['Name','RSVP'],e.guests.map(g=>[g.n,g.s]))}
<h2>Timeline</h2>${t(['Time','Activity'],[...e.timeline].sort((a,b)=>a.t.localeCompare(b.t)).map(x=>[x.t,x.a]))}
<h2>Tasks</h2>${t(['Task','Due','Status'],e.tasks.map(x=>[x.t,x.due||'-',x.done?'Done':'Pending']))}`;window.print()}
(async()=>{
  const r=await api('GET','/api/state');
  if(!r.ok){location.href='/Account/Login';return}
  ME=r.data.user;S={events:r.data.events.map(fix)};render();
  if(ME.readOnly)toast('View-only account: you can look around, but changes are not saved.',null,true);
  const lo=document.querySelector('.logout-link');
  if(lo)lo.addEventListener('click',async e=>{e.preventDefault();await flushState();await api('POST','/api/auth/logout');location.href=lo.href});
})();
