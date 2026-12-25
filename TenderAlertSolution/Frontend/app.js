/*  app.js — Tender Alert System frontend logic
    All data lives in localStorage (seeded from embedded JSON on first load).
    Data structures simulated in JS mirror the C# implementations.
*/

// ══════════════════════════════════════════
//  SAMPLE DATA (50 tenders, 3 users)
// ══════════════════════════════════════════
const SEED_TENDERS = [
  {TenderID:"TND001",Title:"Supply of Desktop Computers and Accessories",Department:"IT Department Punjab",Category:"IT",Location:"Lahore",EstimatedBudget:12500000,PublicationDate:"2026-12-05",ClosingDate:"2027-01-04",Description:"Procurement of 250 desktop computers with 8GB RAM, 1TB SSD for government offices."},
  {TenderID:"TND002",Title:"Network Infrastructure Upgrade",Department:"Communication and Works Department",Category:"IT",Location:"Rawalpindi",EstimatedBudget:8750000,PublicationDate:"2026-12-10",ClosingDate:"2027-01-14",Description:"Replacement of outdated switches and routers across 10 district offices."},
  {TenderID:"TND003",Title:"Development of Citizen Portal Web Application",Department:"IT Department Punjab",Category:"IT",Location:"Lahore",EstimatedBudget:5200000,PublicationDate:"2026-12-15",ClosingDate:"2027-01-29",Description:"Design and development of an online citizen service portal with Urdu language support."},
  {TenderID:"TND004",Title:"Construction of New District Court Building",Department:"Communication and Works Department",Category:"Construction",Location:"Gujranwala",EstimatedBudget:95000000,PublicationDate:"2026-11-25",ClosingDate:"2027-01-09",Description:"Three-storey court building with 20 courtrooms, offices, and car parking."},
  {TenderID:"TND005",Title:"Rehabilitation of Rural Roads Phase IV",Department:"Local Government Department",Category:"Construction",Location:"Faisalabad",EstimatedBudget:42000000,PublicationDate:"2026-11-30",ClosingDate:"2027-01-22",Description:"Reconstruction of 45 km of deteriorated rural roads in Tehsil Jaranwala."},
  {TenderID:"TND006",Title:"Construction of Government School Building",Department:"Education Department",Category:"Construction",Location:"Multan",EstimatedBudget:18300000,PublicationDate:"2026-12-17",ClosingDate:"2027-02-08",Description:"New primary school building with 12 classrooms, library, and science lab."},
  {TenderID:"TND007",Title:"Procurement of Surgical Instruments for DHQ Hospital",Department:"Health Department",Category:"Medical Equipment",Location:"Sialkot",EstimatedBudget:6800000,PublicationDate:"2026-12-13",ClosingDate:"2027-01-02",Description:"Supply of WHO-approved surgical instruments for District Headquarters Hospital."},
  {TenderID:"TND008",Title:"Purchase of Ultrasound Machines",Department:"Health Department",Category:"Medical Equipment",Location:"Lahore",EstimatedBudget:11400000,PublicationDate:"2026-12-07",ClosingDate:"2027-01-16",Description:"Procurement of 15 portable ultrasound machines for rural health centers."},
  {TenderID:"TND009",Title:"Supply of ICU Ventilators",Department:"Health Department",Category:"Medical Equipment",Location:"Rawalpindi",EstimatedBudget:22000000,PublicationDate:"2026-12-20",ClosingDate:"2027-01-24",Description:"Procurement of 20 ICU-grade ventilators for Allied Hospital Rawalpindi."},
  {TenderID:"TND010",Title:"Annual Stationery and Office Supplies Contract",Department:"Public Procurement Department",Category:"Office Supplies",Location:"Lahore",EstimatedBudget:3200000,PublicationDate:"2026-12-18",ClosingDate:"2027-01-08",Description:"Annual supply contract for paper, pens, files, and other stationery items."},
  {TenderID:"TND011",Title:"Printing of Official Documents and Forms",Department:"Public Procurement Department",Category:"Office Supplies",Location:"Faisalabad",EstimatedBudget:1750000,PublicationDate:"2026-12-22",ClosingDate:"2027-01-15",Description:"High-volume printing of official government forms and certificates."},
  {TenderID:"TND012",Title:"Procurement of Police Patrol Vehicles",Department:"Punjab Police",Category:"Transportation",Location:"Lahore",EstimatedBudget:35600000,PublicationDate:"2026-12-03",ClosingDate:"2027-01-06",Description:"Purchase of 40 four-wheel-drive patrol vehicles equipped with communication systems."},
  {TenderID:"TND013",Title:"School Bus Fleet for Government Schools",Department:"Education Department",Category:"Transportation",Location:"Multan",EstimatedBudget:14800000,PublicationDate:"2026-12-14",ClosingDate:"2027-02-03",Description:"Purchase of 20 air-conditioned mini-buses for student transportation."},
  {TenderID:"TND014",Title:"Solar Panel Installation for Government Buildings",Department:"Communication and Works Department",Category:"Electrical Equipment",Location:"Sialkot",EstimatedBudget:27500000,PublicationDate:"2026-12-11",ClosingDate:"2027-02-13",Description:"Installation of 500 kW solar panels on 15 government buildings to reduce electricity costs."},
  {TenderID:"TND015",Title:"Replacement of Street Lights with LED Fixtures",Department:"Local Government Department",Category:"Electrical Equipment",Location:"Gujranwala",EstimatedBudget:9200000,PublicationDate:"2026-12-19",ClosingDate:"2027-01-19",Description:"Replacement of 2,000 conventional street lights with energy-efficient LED fixtures."},
  {TenderID:"TND016",Title:"Procurement of Laptops for Government Schools",Department:"Education Department",Category:"IT",Location:"Faisalabad",EstimatedBudget:9800000,PublicationDate:"2026-12-20",ClosingDate:"2027-01-19",Description:"Supply of 300 laptops for teachers in government high schools."},
  {TenderID:"TND017",Title:"CCTV Surveillance System Installation",Department:"Punjab Police",Category:"IT",Location:"Lahore",EstimatedBudget:14300000,PublicationDate:"2026-12-13",ClosingDate:"2027-01-12",Description:"Installation of 500 HD cameras across 20 police stations in Lahore."},
  {TenderID:"TND018",Title:"Cloud Migration of Revenue Department Systems",Department:"IT Department Punjab",Category:"IT",Location:"Lahore",EstimatedBudget:7600000,PublicationDate:"2026-12-17",ClosingDate:"2027-02-03",Description:"Migration of legacy revenue record systems to secure government cloud infrastructure."},
  {TenderID:"TND019",Title:"Biometric Attendance System for Government Offices",Department:"Public Procurement Department",Category:"IT",Location:"Multan",EstimatedBudget:3400000,PublicationDate:"2026-12-19",ClosingDate:"2027-01-16",Description:"Supply and installation of biometric devices across 50 government offices in Multan."},
  {TenderID:"TND020",Title:"Data Center Equipment Procurement",Department:"IT Department Punjab",Category:"IT",Location:"Lahore",EstimatedBudget:22100000,PublicationDate:"2026-12-07",ClosingDate:"2027-01-24",Description:"Procurement of servers, UPS units, and networking equipment for primary data center."},
  {TenderID:"TND021",Title:"Cybersecurity Audit and Penetration Testing",Department:"IT Department Punjab",Category:"IT",Location:"Lahore",EstimatedBudget:4500000,PublicationDate:"2026-12-21",ClosingDate:"2027-01-22",Description:"Annual security audit and vulnerability assessment of government IT infrastructure."},
  {TenderID:"TND022",Title:"Tablet Devices for Field Health Workers",Department:"Health Department",Category:"IT",Location:"Gujranwala",EstimatedBudget:6200000,PublicationDate:"2026-12-16",ClosingDate:"2027-01-26",Description:"Supply of 400 rugged tablets for community health workers in rural areas."},
  {TenderID:"TND023",Title:"Construction of Rural Health Center",Department:"Health Department",Category:"Construction",Location:"Sialkot",EstimatedBudget:24000000,PublicationDate:"2026-12-11",ClosingDate:"2027-02-13",Description:"A 20-bed rural health center with OPD, maternity ward, and pharmacy."},
  {TenderID:"TND024",Title:"Rehabilitation of Old Government Hospital Building",Department:"Health Department",Category:"Construction",Location:"Rawalpindi",EstimatedBudget:61000000,PublicationDate:"2026-12-05",ClosingDate:"2027-01-29",Description:"Structural repair, waterproofing, and renovation of Allied Hospital block B."},
  {TenderID:"TND025",Title:"Construction of Police Barracks",Department:"Punjab Police",Category:"Construction",Location:"Lahore",EstimatedBudget:38500000,PublicationDate:"2026-12-14",ClosingDate:"2027-02-05",Description:"Residential barracks for 200 police personnel with dining and recreational facilities."},
  {TenderID:"TND026",Title:"Bridge Construction over Chenab River",Department:"Communication and Works Department",Category:"Construction",Location:"Faisalabad",EstimatedBudget:120000000,PublicationDate:"2026-11-15",ClosingDate:"2027-02-23",Description:"Two-lane RCC bridge of 180 metres connecting district Faisalabad and Chiniot."},
  {TenderID:"TND027",Title:"Boundary Wall and Gate for Government College",Department:"Education Department",Category:"Construction",Location:"Sialkot",EstimatedBudget:8900000,PublicationDate:"2026-12-18",ClosingDate:"2027-01-14",Description:"Construction of 2.5 km perimeter boundary wall with main gate and security cabin."},
  {TenderID:"TND028",Title:"Construction of Food Storage Warehouses",Department:"Public Procurement Department",Category:"Construction",Location:"Multan",EstimatedBudget:31000000,PublicationDate:"2026-12-09",ClosingDate:"2027-02-18",Description:"Two climate-controlled food grain storage warehouses with 5000-tonne capacity each."},
  {TenderID:"TND029",Title:"Renovation of Deputy Commissioner Office",Department:"Local Government Department",Category:"Construction",Location:"Gujranwala",EstimatedBudget:12700000,PublicationDate:"2026-12-22",ClosingDate:"2027-01-24",Description:"Full renovation including false ceiling, flooring, electrical rewiring, and painting."},
  {TenderID:"TND030",Title:"Supply of Digital X-Ray Machines",Department:"Health Department",Category:"Medical Equipment",Location:"Lahore",EstimatedBudget:17600000,PublicationDate:"2026-12-15",ClosingDate:"2027-01-20",Description:"Procurement of 10 digital radiography systems for THQ hospitals."},
  {TenderID:"TND031",Title:"Dental Equipment for Government Dispensaries",Department:"Health Department",Category:"Medical Equipment",Location:"Faisalabad",EstimatedBudget:4100000,PublicationDate:"2026-12-19",ClosingDate:"2027-01-12",Description:"Supply of dental chairs, air compressors, and hand instruments for 15 dispensaries."},
  {TenderID:"TND032",Title:"Ambulance Fleet Procurement",Department:"Health Department",Category:"Medical Equipment",Location:"Lahore",EstimatedBudget:28000000,PublicationDate:"2026-12-03",ClosingDate:"2027-01-08",Description:"Purchase of 20 fully equipped advanced life support ambulances."},
  {TenderID:"TND033",Title:"Dialysis Machines for Kidney Centre",Department:"Health Department",Category:"Medical Equipment",Location:"Multan",EstimatedBudget:19500000,PublicationDate:"2026-12-17",ClosingDate:"2027-01-30",Description:"Procurement of 25 haemodialysis machines with reverse osmosis water treatment units."},
  {TenderID:"TND034",Title:"Laparoscopic Surgery Equipment",Department:"Health Department",Category:"Medical Equipment",Location:"Rawalpindi",EstimatedBudget:9200000,PublicationDate:"2026-12-12",ClosingDate:"2027-01-17",Description:"Supply of laparoscopy towers, instruments, and training for 5 district hospitals."},
  {TenderID:"TND035",Title:"Office Furniture for New District Headquarters",Department:"Local Government Department",Category:"Office Supplies",Location:"Sialkot",EstimatedBudget:5600000,PublicationDate:"2026-12-16",ClosingDate:"2027-01-21",Description:"Supply of desks, chairs, cabinets, and meeting room furniture for new DHQ."},
  {TenderID:"TND036",Title:"Photocopiers and Printers for Government Offices",Department:"Public Procurement Department",Category:"Office Supplies",Location:"Rawalpindi",EstimatedBudget:2900000,PublicationDate:"2026-12-20",ClosingDate:"2027-01-10",Description:"Supply of 50 multifunction laser printers for district government offices."},
  {TenderID:"TND037",Title:"Ambulance Motorcycles for Rural Areas",Department:"Health Department",Category:"Transportation",Location:"Gujranwala",EstimatedBudget:3100000,PublicationDate:"2026-12-21",ClosingDate:"2027-01-13",Description:"Supply of 50 motorcycles equipped with first aid kits for community health workers."},
  {TenderID:"TND038",Title:"Staff Transport Vehicles for Education Department",Department:"Education Department",Category:"Transportation",Location:"Faisalabad",EstimatedBudget:8400000,PublicationDate:"2026-12-09",ClosingDate:"2027-01-27",Description:"Purchase of 12 minivans for staff transportation to remote school postings."},
  {TenderID:"TND039",Title:"Fire Tenders for Municipal Corporation",Department:"Local Government Department",Category:"Transportation",Location:"Lahore",EstimatedBudget:42000000,PublicationDate:"2026-12-06",ClosingDate:"2027-02-07",Description:"Procurement of 8 modern fire fighting vehicles with hydraulic ladder and foam system."},
  {TenderID:"TND040",Title:"Garbage Collection Trucks",Department:"Local Government Department",Category:"Transportation",Location:"Faisalabad",EstimatedBudget:26500000,PublicationDate:"2026-12-12",ClosingDate:"2027-01-31",Description:"Supply of 15 compactor garbage trucks for solid waste management."},
  {TenderID:"TND041",Title:"Diesel Generators for Hospitals",Department:"Health Department",Category:"Electrical Equipment",Location:"Rawalpindi",EstimatedBudget:11800000,PublicationDate:"2026-12-15",ClosingDate:"2027-01-14",Description:"Supply and installation of 15 heavy-duty generators for uninterrupted hospital power."},
  {TenderID:"TND042",Title:"Electrical Rewiring of Government Schools",Department:"Education Department",Category:"Electrical Equipment",Location:"Multan",EstimatedBudget:6300000,PublicationDate:"2026-12-18",ClosingDate:"2027-01-23",Description:"Complete electrical rewiring, MCB panel replacement, and earthing in 30 schools."},
  {TenderID:"TND043",Title:"Solar Water Pumps for Rural Communities",Department:"Local Government Department",Category:"Electrical Equipment",Location:"Sialkot",EstimatedBudget:8900000,PublicationDate:"2026-12-14",ClosingDate:"2027-02-01",Description:"Installation of 100 solar-powered water pumps in villages without grid electricity."},
  {TenderID:"TND044",Title:"UPS Systems for Revenue Offices",Department:"IT Department Punjab",Category:"Electrical Equipment",Location:"Lahore",EstimatedBudget:4200000,PublicationDate:"2026-12-20",ClosingDate:"2027-01-11",Description:"Supply of industrial UPS units to protect revenue data from power outages."},
  {TenderID:"TND045",Title:"High-Mast Lighting for Sports Stadiums",Department:"Local Government Department",Category:"Electrical Equipment",Location:"Gujranwala",EstimatedBudget:7600000,PublicationDate:"2026-12-17",ClosingDate:"2027-01-25",Description:"Installation of 60-metre high-mast LED floodlights at 4 district sports grounds."},
  {TenderID:"TND046",Title:"Supply of Agricultural Equipment to Farmers",Department:"Agriculture Department",Category:"Agriculture",Location:"Lahore",EstimatedBudget:18200000,PublicationDate:"2026-12-08",ClosingDate:"2027-02-05",Description:"Subsidised supply of tractors, tillers, and seed drills to small-scale farmers."},
  {TenderID:"TND047",Title:"Irrigation Canal Desilting and Repair",Department:"Irrigation Department",Category:"Construction",Location:"Multan",EstimatedBudget:33400000,PublicationDate:"2026-11-30",ClosingDate:"2027-02-11",Description:"Desilting of 120 km of secondary irrigation canals and repair of sluice gates."},
  {TenderID:"TND048",Title:"Textbooks and Learning Materials for Schools",Department:"Education Department",Category:"Office Supplies",Location:"Faisalabad",EstimatedBudget:7100000,PublicationDate:"2026-12-23",ClosingDate:"2027-01-09",Description:"Supply of curriculum-approved textbooks and workbooks for grades 1-8."},
  {TenderID:"TND049",Title:"Uniforms and Protective Gear for Police",Department:"Punjab Police",Category:"Office Supplies",Location:"Lahore",EstimatedBudget:9800000,PublicationDate:"2026-12-11",ClosingDate:"2027-01-17",Description:"Annual supply contract for police uniforms, boots, and safety equipment."},
  {TenderID:"TND050",Title:"Water Treatment Plant for Rural Town",Department:"Local Government Department",Category:"Construction",Location:"Rawalpindi",EstimatedBudget:54000000,PublicationDate:"2026-12-04",ClosingDate:"2027-02-23",Description:"Design and construction of a 2 MGD water treatment and filtration plant."},
];

const SEED_USERS = [
  {UserID:"USR001",Name:"Ali Hassan",  Email:"ali.hassan@example.com",  Subscriptions:["IT","Construction"]},
  {UserID:"USR002",Name:"Ahmed Raza",  Email:"ahmed.raza@example.com",  Subscriptions:["IT","Medical Equipment","Transportation"]},
  {UserID:"USR003",Name:"Fatima Malik",Email:"fatima.malik@example.com",Subscriptions:["Medical Equipment","Office Supplies","Electrical Equipment"]},
];

// ══════════════════════════════════════════
//  STATE
// ══════════════════════════════════════════
let tenders = [];
let users   = [];
let notifications = [];
let selectedUserID = null;

// ══════════════════════════════════════════
//  PERSISTENCE (localStorage)
// ══════════════════════════════════════════
function loadData() {
  const st = localStorage.getItem('tas_tenders');
  const su = localStorage.getItem('tas_users');
  const sn = localStorage.getItem('tas_notifications');
  if (st) { tenders = JSON.parse(st); } else { tenders = JSON.parse(JSON.stringify(SEED_TENDERS)); saveData(); }
  if (su) { users   = JSON.parse(su); } else { users   = JSON.parse(JSON.stringify(SEED_USERS));   saveData(); }
  if (sn) { notifications = JSON.parse(sn); } else { notifications = []; }
}
function saveData() {
  localStorage.setItem('tas_tenders',       JSON.stringify(tenders));
  localStorage.setItem('tas_users',         JSON.stringify(users));
  localStorage.setItem('tas_notifications', JSON.stringify(notifications));
}

// ══════════════════════════════════════════
//  NAVIGATION
// ══════════════════════════════════════════
document.querySelectorAll('.nav-link').forEach(a => {
  a.addEventListener('click', e => {
    e.preventDefault();
    const page = a.dataset.page;
    document.querySelectorAll('.nav-link').forEach(x => x.classList.remove('active'));
    document.querySelectorAll('.page').forEach(x => x.classList.remove('active'));
    a.classList.add('active');
    document.getElementById('page-' + page).classList.add('active');
    renderPage(page);
  });
});

function renderPage(page) {
  switch(page) {
    case 'dashboard':     renderDashboard();     break;
    case 'tenders':       renderTenders();       break;
    case 'search':        initSearch();          break;
    case 'deadlines':     renderDeadlines();     break;
    case 'users':         renderUsers();         break;
    case 'notifications': renderNotifications(); break;
  }
}

// ══════════════════════════════════════════
//  HELPERS
// ══════════════════════════════════════════
function daysLeft(dateStr) {
  const today = new Date(); today.setHours(0,0,0,0);
  const d     = new Date(dateStr); d.setHours(0,0,0,0);
  return Math.round((d - today) / 86400000);
}
function fmtDate(str)   { return new Date(str).toLocaleDateString('en-GB',{day:'2-digit',month:'short',year:'numeric'}); }
function fmtBudget(n)   { return 'PKR ' + Number(n).toLocaleString(); }
function statusBadge(dl) {
  if (dl < 0)  return '<span class="badge badge-expired">Expired</span>';
  if (dl <= 7) return '<span class="badge badge-urgent">URGENT</span>';
  if (dl <= 30)return '<span class="badge badge-warning">Closing</span>';
  return '<span class="badge badge-ok">Open</span>';
}

// ══════════════════════════════════════════
//  DASHBOARD
// ══════════════════════════════════════════
function renderDashboard() {
  const today = new Date(); today.setHours(0,0,0,0);
  const urgent = tenders.filter(t => { const d=daysLeft(t.ClosingDate); return d>=0&&d<=7; }).length;
  const pNoti  = notifications.filter(n => !n.IsRead).length;

  const stats = [
    { icon:'📋', value: tenders.length,          label:'Total Tenders',    color:'var(--primary)' },
    { icon:'👤', value: users.length,             label:'Registered Users', color:'var(--success)' },
    { icon:'🔔', value: pNoti,                    label:'Unread Alerts',    color:'var(--warning)' },
    { icon:'🚨', value: urgent,                   label:'Closing ≤ 7 Days', color:'var(--danger)'  },
  ];
  document.getElementById('stats-row').innerHTML = stats.map(s =>
    `<div class="stat-card" style="--sc-color:${s.color}">
       <div class="stat-icon">${s.icon}</div>
       <div class="stat-value">${s.value}</div>
       <div class="stat-label">${s.label}</div>
     </div>`
  ).join('');

  // Deadline table (top 8 open, sorted by closing date)
  const sorted = [...tenders].filter(t => daysLeft(t.ClosingDate) >= 0)
                              .sort((a,b) => new Date(a.ClosingDate)-new Date(b.ClosingDate))
                              .slice(0, 8);
  const tbody = document.querySelector('#dash-deadline-table tbody');
  tbody.innerHTML = sorted.map(t => {
    const dl = daysLeft(t.ClosingDate);
    return `<tr>
      <td><strong>${t.TenderID}</strong></td>
      <td>${t.Title}</td>
      <td>${fmtDate(t.ClosingDate)}</td>
      <td>${dl} days</td>
      <td>${statusBadge(dl)}</td>
    </tr>`;
  }).join('');

  // Category bar chart
  const cats = {};
  tenders.forEach(t => cats[t.Category] = (cats[t.Category]||0) + 1);
  const max = Math.max(...Object.values(cats));
  document.getElementById('category-chart').innerHTML = Object.entries(cats)
    .sort((a,b) => b[1]-a[1])
    .map(([cat, cnt]) =>
      `<div class="chart-row">
        <div class="chart-label"><span>${cat}</span><span>${cnt}</span></div>
        <div class="chart-bar-wrap">
          <div class="chart-bar" style="width:${Math.round(cnt/max*100)}%"></div>
        </div>
      </div>`
    ).join('');
}

// ══════════════════════════════════════════
//  TENDERS TABLE
// ══════════════════════════════════════════
function renderTenders(filterText='', filterCat='', filterLoc='') {
  // Populate filter dropdowns on first call
  const catSel = document.getElementById('cat-filter');
  const locSel = document.getElementById('loc-filter');
  if (catSel.options.length === 1) {
    [...new Set(tenders.map(t=>t.Category))].sort().forEach(c => catSel.add(new Option(c,c)));
  }
  if (locSel.options.length === 1) {
    [...new Set(tenders.map(t=>t.Location))].sort().forEach(l => locSel.add(new Option(l,l)));
  }

  const q   = filterText.toLowerCase();
  const filtered = tenders.filter(t => {
    const match = !q || [t.TenderID,t.Title,t.Department,t.Category,t.Location].some(x=>x.toLowerCase().includes(q));
    const catOk = !filterCat || t.Category === filterCat;
    const locOk = !filterLoc || t.Location === filterLoc;
    return match && catOk && locOk;
  });

  const tbody = document.querySelector('#tenders-table tbody');
  tbody.innerHTML = filtered.map(t => {
    const dl = daysLeft(t.ClosingDate);
    return `<tr>
      <td><strong>${t.TenderID}</strong></td>
      <td><a href="#" onclick="showDetail('${t.TenderID}');return false;" style="color:var(--primary);text-decoration:none;font-weight:500">${t.Title}</a></td>
      <td>${t.Department}</td>
      <td><span class="badge">${t.Category}</span></td>
      <td>${t.Location}</td>
      <td>${fmtBudget(t.EstimatedBudget)}</td>
      <td>${fmtDate(t.ClosingDate)}</td>
      <td>${statusBadge(dl)}</td>
      <td>
        <button class="btn-icon" title="View" onclick="showDetail('${t.TenderID}')">👁</button>
        <button class="btn-icon" title="Edit" onclick="openEditModal('${t.TenderID}')">✏️</button>
        <button class="btn-icon" title="Delete" onclick="deleteTender('${t.TenderID}')">🗑</button>
      </td>
    </tr>`;
  }).join('') || `<tr><td colspan="9" style="text-align:center;color:var(--muted);padding:30px">No tenders found.</td></tr>`;
  document.getElementById('tender-count').textContent = `Showing ${filtered.length} of ${tenders.length} tenders`;
}

document.getElementById('tender-filter').addEventListener('input', function() {
  renderTenders(this.value, document.getElementById('cat-filter').value, document.getElementById('loc-filter').value);
});
document.getElementById('cat-filter').addEventListener('change', function() {
  renderTenders(document.getElementById('tender-filter').value, this.value, document.getElementById('loc-filter').value);
});
document.getElementById('loc-filter').addEventListener('change', function() {
  renderTenders(document.getElementById('tender-filter').value, document.getElementById('cat-filter').value, this.value);
});

// ══════════════════════════════════════════
//  DETAIL MODAL
// ══════════════════════════════════════════
function showDetail(id) {
  const t = tenders.find(x => x.TenderID === id);
  if (!t) return;
  document.getElementById('detail-title').textContent = `Tender — ${t.TenderID}`;
  document.getElementById('detail-body').innerHTML = `
    <div class="detail-grid">
      <div class="detail-item"><label>Tender ID</label><div class="val">${t.TenderID}</div></div>
      <div class="detail-item"><label>Category</label><div class="val"><span class="badge">${t.Category}</span></div></div>
      <div class="detail-item full"><label>Title</label><div class="val" style="font-size:1.05rem;font-weight:700">${t.Title}</div></div>
      <hr class="detail-divider"/>
      <div class="detail-item"><label>Department</label><div class="val">${t.Department}</div></div>
      <div class="detail-item"><label>Location</label><div class="val">${t.Location}</div></div>
      <div class="detail-item"><label>Budget</label><div class="val">${fmtBudget(t.EstimatedBudget)}</div></div>
      <div class="detail-item"><label>Status</label><div class="val">${statusBadge(daysLeft(t.ClosingDate))}</div></div>
      <div class="detail-item"><label>Published</label><div class="val">${fmtDate(t.PublicationDate)}</div></div>
      <div class="detail-item"><label>Closing</label><div class="val">${fmtDate(t.ClosingDate)}</div></div>
      <div class="detail-item full"><label>Description</label><div class="val">${t.Description}</div></div>
    </div>`;
  document.getElementById('detail-overlay').classList.remove('hidden');
}
function closeDetail() { document.getElementById('detail-overlay').classList.add('hidden'); }

// ══════════════════════════════════════════
//  ADD / EDIT MODAL
// ══════════════════════════════════════════
let editingID = null;

function openAddModal() {
  editingID = null;
  document.getElementById('modal-title').textContent = 'Add New Tender';
  ['m-id','m-title','m-dept','m-loc','m-desc'].forEach(id => document.getElementById(id).value='');
  document.getElementById('m-budget').value = '';
  document.getElementById('m-id').disabled   = false;
  const today = new Date().toISOString().split('T')[0];
  const close = new Date(Date.now()+30*86400000).toISOString().split('T')[0];
  document.getElementById('m-pub').value   = today;
  document.getElementById('m-close').value = close;
  document.getElementById('modal-err').classList.add('hidden');
  document.getElementById('modal-overlay').classList.remove('hidden');
}

function openEditModal(id) {
  const t = tenders.find(x => x.TenderID === id);
  if (!t) return;
  editingID = id;
  document.getElementById('modal-title').textContent = `Edit Tender — ${id}`;
  document.getElementById('m-id').value     = t.TenderID;
  document.getElementById('m-id').disabled  = true;
  document.getElementById('m-title').value  = t.Title;
  document.getElementById('m-dept').value   = t.Department;
  document.getElementById('m-cat').value    = t.Category;
  document.getElementById('m-loc').value    = t.Location;
  document.getElementById('m-budget').value = t.EstimatedBudget;
  document.getElementById('m-pub').value    = t.PublicationDate;
  document.getElementById('m-close').value  = t.ClosingDate;
  document.getElementById('m-desc').value   = t.Description;
  document.getElementById('modal-err').classList.add('hidden');
  document.getElementById('modal-overlay').classList.remove('hidden');
}

function closeModal() { document.getElementById('modal-overlay').classList.add('hidden'); }

function saveTender() {
  const id     = document.getElementById('m-id').value.trim().toUpperCase();
  const title  = document.getElementById('m-title').value.trim();
  const dept   = document.getElementById('m-dept').value.trim();
  const cat    = document.getElementById('m-cat').value;
  const loc    = document.getElementById('m-loc').value.trim();
  const budget = parseFloat(document.getElementById('m-budget').value);
  const pub    = document.getElementById('m-pub').value;
  const close  = document.getElementById('m-close').value;
  const desc   = document.getElementById('m-desc').value.trim();
  const errEl  = document.getElementById('modal-err');

  if (!id||!title||!dept||!loc||isNaN(budget)||budget<0||!close) {
    errEl.textContent = 'Please fill all required fields with valid values.';
    errEl.classList.remove('hidden'); return;
  }
  if (close < pub) { errEl.textContent = 'Closing date cannot be before publication date.'; errEl.classList.remove('hidden'); return; }
  if (!editingID && tenders.find(t => t.TenderID === id)) {
    errEl.textContent = `Tender ID "${id}" already exists.`; errEl.classList.remove('hidden'); return;
  }

  const tender = { TenderID:id, Title:title, Department:dept, Category:cat, Location:loc,
                   EstimatedBudget:budget, PublicationDate:pub, ClosingDate:close, Description:desc };

  if (editingID) {
    const idx = tenders.findIndex(t => t.TenderID === editingID);
    tenders[idx] = tender;
  } else {
    tenders.push(tender);
    // Check subscriptions and generate notifications
    users.forEach(u => {
      if ((u.Subscriptions||[]).includes(cat)) {
        notifications.push({ ID: Date.now()+Math.random(), UserID:u.UserID, UserName:u.Name,
          TenderID:id, TenderTitle:title, Category:cat, ClosingDate:close,
          CreatedAt: new Date().toISOString(), IsRead:false });
      }
    });
  }

  saveData();
  closeModal();
  renderTenders();
  errEl.classList.add('hidden');
}

// ══════════════════════════════════════════
//  DELETE
// ══════════════════════════════════════════
function deleteTender(id) {
  if (!confirm(`Delete tender "${id}"? This cannot be undone.`)) return;
  tenders = tenders.filter(t => t.TenderID !== id);
  saveData();
  renderTenders();
}

// ══════════════════════════════════════════
//  SEARCH
// ══════════════════════════════════════════
function initSearch() {
  // Populate category and location selects
  const catSel = document.getElementById('search-cat-val');
  const locSel = document.getElementById('search-loc-val');
  catSel.innerHTML = '';
  locSel.innerHTML = '';
  [...new Set(tenders.map(t=>t.Category))].sort().forEach(c => catSel.add(new Option(c,c)));
  [...new Set(tenders.map(t=>t.Location))].sort().forEach(l => locSel.add(new Option(l,l)));
}

document.querySelectorAll('.stab').forEach(btn => {
  btn.addEventListener('click', () => {
    document.querySelectorAll('.stab').forEach(x=>x.classList.remove('active'));
    document.querySelectorAll('.stab-content').forEach(x=>x.classList.remove('active'));
    btn.classList.add('active');
    document.getElementById('stab-'+btn.dataset.stab).classList.add('active');
    document.getElementById('search-results-wrap').style.display='none';
  });
});

function showSearchResults(results) {
  const wrap = document.getElementById('search-results-wrap');
  wrap.style.display = 'block';
  document.getElementById('search-result-count').textContent = `${results.length} result(s) found`;
  const tbody = document.querySelector('#search-result-table tbody');
  tbody.innerHTML = results.map(t =>
    `<tr>
      <td><strong>${t.TenderID}</strong></td>
      <td>${t.Title}</td>
      <td>${t.Department}</td>
      <td><span class="badge">${t.Category}</span></td>
      <td>${t.Location}</td>
      <td>${fmtBudget(t.EstimatedBudget)}</td>
      <td>${fmtDate(t.ClosingDate)}</td>
    </tr>`
  ).join('') || `<tr><td colspan="7" style="text-align:center;padding:24px;color:var(--muted)">No results found.</td></tr>`;
}

function searchByID() {
  const id = document.getElementById('search-id-val').value.trim().toUpperCase();
  const t  = tenders.find(x => x.TenderID === id);
  showSearchResults(t ? [t] : []);
}
function searchByPrefix() {
  const prefix = document.getElementById('search-prefix-val').value.trim().toLowerCase();
  if (!prefix) return;
  showSearchResults(tenders.filter(t => t.Title.toLowerCase().startsWith(prefix)));
}
function searchByDate() {
  const date = document.getElementById('search-date-val').value;
  if (!date) return;
  showSearchResults(tenders.filter(t => t.ClosingDate === date));
}
function searchByCategory() {
  const cat = document.getElementById('search-cat-val').value;
  showSearchResults(tenders.filter(t => t.Category === cat));
}
function searchByLocation() {
  const loc = document.getElementById('search-loc-val').value;
  showSearchResults(tenders.filter(t => t.Location === loc));
}

// ══════════════════════════════════════════
//  DEADLINES (Min Heap simulation)
// ══════════════════════════════════════════
function renderDeadlines() {
  // Sort all tenders by closing date (simulates Min Heap extract-min order)
  const sorted = [...tenders].sort((a,b) => new Date(a.ClosingDate)-new Date(b.ClosingDate));
  const tbody  = document.querySelector('#deadline-table tbody');
  tbody.innerHTML = sorted.map((t,i) => {
    const dl = daysLeft(t.ClosingDate);
    const rowStyle = dl<0 ? 'color:var(--muted)' : dl<=7 ? 'color:var(--danger);font-weight:600' : dl<=30 ? 'color:var(--warning)' : '';
    return `<tr style="${rowStyle}">
      <td>${i+1}</td>
      <td><strong>${t.TenderID}</strong></td>
      <td>${t.Title}</td>
      <td>${t.Department}</td>
      <td><span class="badge">${t.Category}</span></td>
      <td>${fmtDate(t.ClosingDate)}</td>
      <td>${dl < 0 ? '—' : dl+' days'}</td>
      <td>${statusBadge(dl)}</td>
    </tr>`;
  }).join('');
}

// ══════════════════════════════════════════
//  USERS
// ══════════════════════════════════════════
function renderUsers() {
  const tbody = document.querySelector('#users-table tbody');
  tbody.innerHTML = users.map(u =>
    `<tr onclick="selectUser('${u.UserID}')" style="cursor:pointer">
       <td><strong>${u.UserID}</strong></td>
       <td>${u.Name}</td>
       <td>${u.Email}</td>
       <td>${(u.Subscriptions||[]).map(s=>`<span class="badge">${s}</span>`).join(' ')}</td>
     </tr>`
  ).join('') || `<tr><td colspan="4" style="text-align:center;padding:20px;color:var(--muted)">No users yet.</td></tr>`;

  // Populate subscription category dropdown
  const sel = document.getElementById('sub-cat-select');
  sel.innerHTML = '';
  ['IT','Construction','Medical Equipment','Office Supplies','Transportation','Electrical Equipment','Agriculture'].forEach(c => sel.add(new Option(c,c)));
}

function selectUser(id) {
  selectedUserID = id;
  const u = users.find(x=>x.UserID===id);
  if (!u) return;
  document.getElementById('sub-panel-title').textContent = `Subscriptions — ${u.Name}`;
  renderChips(u);
}

function renderChips(u) {
  const list = document.getElementById('sub-list');
  list.innerHTML = (u.Subscriptions||[]).map(s =>
    `<span class="chip">${s} <span class="chip-remove" onclick="unsubCat('${u.UserID}','${s}')">✕</span></span>`
  ).join('') || '<span style="color:var(--muted);font-size:.88rem">No subscriptions yet.</span>';
}

function subscribeCat() {
  if (!selectedUserID) { alert('Select a user first.'); return; }
  const cat = document.getElementById('sub-cat-select').value;
  const u   = users.find(x=>x.UserID===selectedUserID);
  if (!u) return;
  if (!u.Subscriptions) u.Subscriptions = [];
  if (!u.Subscriptions.includes(cat)) u.Subscriptions.push(cat);
  saveData(); renderUsers(); renderChips(u);
}

function unsubCat(uid, cat) {
  const u = users.find(x=>x.UserID===uid);
  if (!u) return;
  u.Subscriptions = (u.Subscriptions||[]).filter(s=>s!==cat);
  saveData(); renderUsers(); renderChips(u);
}

function registerUser() {
  const id    = document.getElementById('new-uid').value.trim();
  const name  = document.getElementById('new-uname').value.trim();
  const email = document.getElementById('new-uemail').value.trim();
  if (!id||!name) { alert('ID and Name are required.'); return; }
  if (users.find(u=>u.UserID===id)) { alert('User ID already exists.'); return; }
  users.push({UserID:id, Name:name, Email:email, Subscriptions:[]});
  saveData(); renderUsers();
  document.getElementById('new-uid').value = document.getElementById('new-uname').value = document.getElementById('new-uemail').value = '';
}

// ══════════════════════════════════════════
//  NOTIFICATIONS
// ══════════════════════════════════════════
function renderNotifications() {
  // Populate user filter
  const sel = document.getElementById('noti-user-filter');
  if (sel.options.length === 1) {
    users.forEach(u => sel.add(new Option(u.Name + ' (' + u.UserID + ')', u.UserID)));
  }

  const filterUID   = sel.value;
  const unreadOnly  = document.getElementById('show-unread-only').checked;

  let list = [...notifications].reverse();
  if (filterUID)   list = list.filter(n => n.UserID === filterUID);
  if (unreadOnly)  list = list.filter(n => !n.IsRead);

  const container = document.getElementById('noti-list');
  container.innerHTML = list.map(n =>
    `<div class="noti-card ${n.IsRead?'read':''}">
       <div>
         <div class="noti-title">[${n.TenderID}] ${n.TenderTitle}</div>
         <div style="color:var(--text-sm);font-size:.88rem;margin-top:2px">Hello <strong>${n.UserName}</strong> — a tender matching your subscription is available.</div>
         <div class="noti-meta">
           <span>📂 ${n.Category}</span>
           <span>📅 Closing: ${fmtDate(n.ClosingDate)}</span>
           <span>🕐 ${new Date(n.CreatedAt).toLocaleString()}</span>
         </div>
       </div>
       <div class="noti-actions">
         ${!n.IsRead ? `<button class="btn-primary" style="font-size:.8rem;padding:5px 12px" onclick="markRead('${n.ID}')">Mark Read</button>` : '<span class="badge badge-expired">Read</span>'}
       </div>
     </div>`
  ).join('') || '<div style="color:var(--muted);text-align:center;padding:40px">No notifications.</div>';
}

function markRead(id) {
  const n = notifications.find(x => String(x.ID) === String(id));
  if (n) { n.IsRead = true; saveData(); renderNotifications(); renderDashboard(); }
}

// ══════════════════════════════════════════
//  INIT
// ══════════════════════════════════════════
loadData();
renderDashboard();
