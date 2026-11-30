// Login / register handling: client-side validation, then the ASP.NET Core API (SQL Server + cookie auth)
(function(){
  const lf=document.getElementById('loginForm'),rf=document.getElementById('registerForm');
  if(!lf||!rf)return;
  const msg=t=>{let d=document.getElementById('lerr');if(!d){d=document.createElement('div');d.id='lerr';d.style.cssText='color:#c9705c;margin-bottom:15px;font-size:.9rem';document.querySelector('.auth-logo').after(d)}d.textContent=t};
  const enter=()=>{location.href=lf.dataset.dash||'/Dashboard'};
  lf.addEventListener('submit',async e=>{e.preventDefault();
    const r=await api('POST','/api/auth/login',{email:lf.email.value.trim(),password:lf.password.value});
    if(r.ok)enter();else msg((r.data&&r.data.error)||'Invalid credentials. Try again, or create an account.')});
  rf.addEventListener('submit',async e=>{e.preventDefault();const [n,m,p]=[...rf.querySelectorAll('input')].map(i=>i.value.trim());
    if(n.length<2)return msg('Please enter your full name.');
    if(!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(m))return msg('Please enter a valid email address.');
    if(p.length<6)return msg('Password must be at least 6 characters.');
    const r=await api('POST','/api/auth/register',{fullName:n,email:m,password:rf.querySelectorAll('input')[2].value});
    if(r.ok)return enter();
    if(r.status==409){toggleAuth();}
    msg((r.data&&r.data.error)||'Could not create the account.')});
  if(new URLSearchParams(location.search).get('register'))toggleAuth();
})();
