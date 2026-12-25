// Services/SampleData.cs
// FICTITIOUS demonstration data only. 50 sample tenders.

using System;
using TenderAlertSystem.Models;

namespace TenderAlertSystem.Services
{
    public static class SampleData
    {
        public static Tender[] GetSampleTenders()
        {
            DateTime t = DateTime.Today;
            return new Tender[]
            {
                // ---- IT (1-10) ----
                new Tender("TND001","Supply of Desktop Computers and Accessories","IT Department Punjab","IT","Lahore",12_500_000m,t.AddDays(-20),t.AddDays(10),"Procurement of 250 desktop computers with 8GB RAM, 1TB SSD for government offices."),
                new Tender("TND002","Network Infrastructure Upgrade","Communication and Works Department","IT","Rawalpindi",8_750_000m,t.AddDays(-15),t.AddDays(20),"Replacement of outdated switches and routers across 10 district offices."),
                new Tender("TND003","Development of Citizen Portal Web Application","IT Department Punjab","IT","Lahore",5_200_000m,t.AddDays(-10),t.AddDays(35),"Design and development of an online citizen service portal with Urdu language support."),
                new Tender("TND016","Procurement of Laptops for Government Schools","Education Department","IT","Faisalabad",9_800_000m,t.AddDays(-5),t.AddDays(25),"Supply of 300 laptops for teachers in government high schools."),
                new Tender("TND017","CCTV Surveillance System Installation","Punjab Police","IT","Lahore",14_300_000m,t.AddDays(-12),t.AddDays(18),"Installation of 500 HD cameras across 20 police stations in Lahore."),
                new Tender("TND018","Cloud Migration of Revenue Department Systems","IT Department Punjab","IT","Lahore",7_600_000m,t.AddDays(-8),t.AddDays(40),"Migration of legacy revenue record systems to secure government cloud infrastructure."),
                new Tender("TND019","Biometric Attendance System for Government Offices","Public Procurement Department","IT","Multan",3_400_000m,t.AddDays(-6),t.AddDays(22),"Supply and installation of biometric devices across 50 government offices in Multan."),
                new Tender("TND020","Data Center Equipment Procurement","IT Department Punjab","IT","Lahore",22_100_000m,t.AddDays(-18),t.AddDays(30),"Procurement of servers, UPS units, and networking equipment for primary data center."),
                new Tender("TND021","Cybersecurity Audit and Penetration Testing","IT Department Punjab","IT","Lahore",4_500_000m,t.AddDays(-4),t.AddDays(28),"Annual security audit and vulnerability assessment of government IT infrastructure."),
                new Tender("TND022","Tablet Devices for Field Health Workers","Health Department","IT","Gujranwala",6_200_000m,t.AddDays(-9),t.AddDays(32),"Supply of 400 rugged tablets for community health workers in rural areas."),

                // ---- Construction (11-20) ----
                new Tender("TND004","Construction of New District Court Building","Communication and Works Department","Construction","Gujranwala",95_000_000m,t.AddDays(-30),t.AddDays(15),"Three-storey court building with 20 courtrooms, offices, and car parking."),
                new Tender("TND005","Rehabilitation of Rural Roads Phase IV","Local Government Department","Construction","Faisalabad",42_000_000m,t.AddDays(-25),t.AddDays(28),"Reconstruction of 45 km of deteriorated rural roads in Tehsil Jaranwala."),
                new Tender("TND006","Construction of Government School Building","Education Department","Construction","Multan",18_300_000m,t.AddDays(-8),t.AddDays(45),"New primary school building with 12 classrooms, library, and science lab."),
                new Tender("TND023","Construction of Rural Health Center","Health Department","Construction","Sialkot",24_000_000m,t.AddDays(-14),t.AddDays(50),"A 20-bed rural health center with OPD, maternity ward, and pharmacy."),
                new Tender("TND024","Rehabilitation of Old Government Hospital Building","Health Department","Construction","Rawalpindi",61_000_000m,t.AddDays(-20),t.AddDays(35),"Structural repair, waterproofing, and renovation of Allied Hospital block B."),
                new Tender("TND025","Construction of Police Barracks","Punjab Police","Construction","Lahore",38_500_000m,t.AddDays(-11),t.AddDays(42),"Residential barracks for 200 police personnel with dining and recreational facilities."),
                new Tender("TND026","Bridge Construction over Chenab River","Communication and Works Department","Construction","Faisalabad",120_000_000m,t.AddDays(-40),t.AddDays(60),"Two-lane RCC bridge of 180 metres connecting district Faisalabad and Chiniot."),
                new Tender("TND027","Boundary Wall and Gate for Government College","Education Department","Construction","Sialkot",8_900_000m,t.AddDays(-7),t.AddDays(20),"Construction of 2.5 km perimeter boundary wall with main gate and security cabin."),
                new Tender("TND028","Construction of Food Storage Warehouses","Public Procurement Department","Construction","Multan",31_000_000m,t.AddDays(-16),t.AddDays(55),"Two climate-controlled food grain storage warehouses with 5000-tonne capacity each."),
                new Tender("TND029","Renovation of Deputy Commissioner Office","Local Government Department","Construction","Gujranwala",12_700_000m,t.AddDays(-3),t.AddDays(30),"Full renovation including false ceiling, flooring, electrical rewiring, and painting."),

                // ---- Medical Equipment (21-28) ----
                new Tender("TND007","Procurement of Surgical Instruments for DHQ Hospital","Health Department","Medical Equipment","Sialkot",6_800_000m,t.AddDays(-12),t.AddDays(8),"Supply of WHO-approved surgical instruments for District Headquarters Hospital."),
                new Tender("TND008","Purchase of Ultrasound Machines","Health Department","Medical Equipment","Lahore",11_400_000m,t.AddDays(-18),t.AddDays(22),"Procurement of 15 portable ultrasound machines for rural health centers."),
                new Tender("TND009","Supply of ICU Ventilators","Health Department","Medical Equipment","Rawalpindi",22_000_000m,t.AddDays(-5),t.AddDays(30),"Procurement of 20 ICU-grade ventilators for Allied Hospital Rawalpindi."),
                new Tender("TND030","Supply of Digital X-Ray Machines","Health Department","Medical Equipment","Lahore",17_600_000m,t.AddDays(-10),t.AddDays(26),"Procurement of 10 digital radiography systems for THQ hospitals."),
                new Tender("TND031","Dental Equipment for Government Dispensaries","Health Department","Medical Equipment","Faisalabad",4_100_000m,t.AddDays(-6),t.AddDays(18),"Supply of dental chairs, air compressors, and hand instruments for 15 dispensaries."),
                new Tender("TND032","Ambulance Fleet Procurement","Health Department","Medical Equipment","Lahore",28_000_000m,t.AddDays(-22),t.AddDays(14),"Purchase of 20 fully equipped advanced life support ambulances."),
                new Tender("TND033","Dialysis Machines for Kidney Centre","Health Department","Medical Equipment","Multan",19_500_000m,t.AddDays(-8),t.AddDays(36),"Procurement of 25 haemodialysis machines with reverse osmosis water treatment units."),
                new Tender("TND034","Laparoscopic Surgery Equipment","Health Department","Medical Equipment","Rawalpindi",9_200_000m,t.AddDays(-13),t.AddDays(23),"Supply of laparoscopy towers, instruments, and training for 5 district hospitals."),

                // ---- Office Supplies (29-32) ----
                new Tender("TND010","Annual Stationery and Office Supplies Contract","Public Procurement Department","Office Supplies","Lahore",3_200_000m,t.AddDays(-7),t.AddDays(14),"Annual supply contract for paper, pens, files, and other stationery items."),
                new Tender("TND011","Printing of Official Documents and Forms","Public Procurement Department","Office Supplies","Faisalabad",1_750_000m,t.AddDays(-3),t.AddDays(21),"High-volume printing of official government forms and certificates."),
                new Tender("TND035","Office Furniture for New District Headquarters","Local Government Department","Office Supplies","Sialkot",5_600_000m,t.AddDays(-9),t.AddDays(27),"Supply of desks, chairs, cabinets, and meeting room furniture for new DHQ."),
                new Tender("TND036","Photocopiers and Printers for Government Offices","Public Procurement Department","Office Supplies","Rawalpindi",2_900_000m,t.AddDays(-5),t.AddDays(16),"Supply of 50 multifunction laser printers for district government offices."),

                // ---- Transportation (33-38) ----
                new Tender("TND012","Procurement of Police Patrol Vehicles","Punjab Police","Transportation","Lahore",35_600_000m,t.AddDays(-22),t.AddDays(12),"Purchase of 40 four-wheel-drive patrol vehicles equipped with communication systems."),
                new Tender("TND013","School Bus Fleet for Government Schools","Education Department","Transportation","Multan",14_800_000m,t.AddDays(-11),t.AddDays(40),"Purchase of 20 air-conditioned mini-buses for student transportation."),
                new Tender("TND037","Ambulance Motorcycles for Rural Areas","Health Department","Transportation","Gujranwala",3_100_000m,t.AddDays(-4),t.AddDays(19),"Supply of 50 motorcycles equipped with first aid kits for community health workers."),
                new Tender("TND038","Staff Transport Vehicles for Education Department","Education Department","Transportation","Faisalabad",8_400_000m,t.AddDays(-16),t.AddDays(33),"Purchase of 12 minivans for staff transportation to remote school postings."),
                new Tender("TND039","Fire Tenders for Municipal Corporation","Local Government Department","Transportation","Lahore",42_000_000m,t.AddDays(-19),t.AddDays(44),"Procurement of 8 modern fire fighting vehicles with hydraulic ladder and foam system."),
                new Tender("TND040","Garbage Collection Trucks","Local Government Department","Transportation","Faisalabad",26_500_000m,t.AddDays(-13),t.AddDays(37),"Supply of 15 compactor garbage trucks for solid waste management."),

                // ---- Electrical Equipment (39-45) ----
                new Tender("TND014","Solar Panel Installation for Government Buildings","Communication and Works Department","Electrical Equipment","Sialkot",27_500_000m,t.AddDays(-14),t.AddDays(50),"Installation of 500 kW solar panels on 15 government buildings to reduce electricity costs."),
                new Tender("TND015","Replacement of Street Lights with LED Fixtures","Local Government Department","Electrical Equipment","Gujranwala",9_200_000m,t.AddDays(-6),t.AddDays(25),"Replacement of 2,000 conventional street lights with energy-efficient LED fixtures."),
                new Tender("TND041","Diesel Generators for Hospitals","Health Department","Electrical Equipment","Rawalpindi",11_800_000m,t.AddDays(-10),t.AddDays(20),"Supply and installation of 15 heavy-duty generators for uninterrupted hospital power."),
                new Tender("TND042","Electrical Rewiring of Government Schools","Education Department","Electrical Equipment","Multan",6_300_000m,t.AddDays(-7),t.AddDays(29),"Complete electrical rewiring, MCB panel replacement, and earthing in 30 schools."),
                new Tender("TND043","Solar Water Pumps for Rural Communities","Local Government Department","Electrical Equipment","Sialkot",8_900_000m,t.AddDays(-11),t.AddDays(38),"Installation of 100 solar-powered water pumps in villages without grid electricity."),
                new Tender("TND044","UPS Systems for Revenue Offices","IT Department Punjab","Electrical Equipment","Lahore",4_200_000m,t.AddDays(-5),t.AddDays(17),"Supply of industrial UPS units to protect revenue data from power outages."),
                new Tender("TND045","High-Mast Lighting for Sports Stadiums","Local Government Department","Electrical Equipment","Gujranwala",7_600_000m,t.AddDays(-8),t.AddDays(31),"Installation of 60-metre high-mast LED floodlights at 4 district sports grounds."),

                // ---- Agriculture & Miscellaneous (46-50) ----
                new Tender("TND046","Supply of Agricultural Equipment to Farmers","Agriculture Department","Agriculture","Lahore",18_200_000m,t.AddDays(-17),t.AddDays(42),"Subsidised supply of tractors, tillers, and seed drills to small-scale farmers."),
                new Tender("TND047","Irrigation Canal Desilting and Repair","Irrigation Department","Construction","Multan",33_400_000m,t.AddDays(-25),t.AddDays(48),"Desilting of 120 km of secondary irrigation canals and repair of sluice gates."),
                new Tender("TND048","Textbooks and Learning Materials for Schools","Education Department","Office Supplies","Faisalabad",7_100_000m,t.AddDays(-2),t.AddDays(15),"Supply of curriculum-approved textbooks and workbooks for grades 1-8."),
                new Tender("TND049","Uniforms and Protective Gear for Police","Punjab Police","Office Supplies","Lahore",9_800_000m,t.AddDays(-14),t.AddDays(23),"Annual supply contract for police uniforms, boots, and safety equipment."),
                new Tender("TND050","Water Treatment Plant for Rural Town","Local Government Department","Construction","Rawalpindi",54_000_000m,t.AddDays(-21),t.AddDays(60),"Design and construction of a 2 MGD water treatment and filtration plant."),
            };
        }

        public static (User[] users, string[][] subscriptions) GetSampleUsers()
        {
            User[] users = new User[]
            {
                new User("USR001", "Ali Hassan",   "ali.hassan@example.com"),
                new User("USR002", "Ahmed Raza",   "ahmed.raza@example.com"),
                new User("USR003", "Fatima Malik", "fatima.malik@example.com"),
            };
            string[][] subscriptions = new string[][]
            {
                new[] { "IT", "Construction" },
                new[] { "IT", "Medical Equipment", "Transportation" },
                new[] { "Medical Equipment", "Office Supplies", "Electrical Equipment" },
            };
            return (users, subscriptions);
        }
    }
}
