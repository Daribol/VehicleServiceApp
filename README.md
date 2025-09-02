# VehicleServiceApp – Windows Forms App  

**VehicleServiceApp** is a desktop application built with **Windows Forms** and **SQL Server**.  
It is designed for managing vehicles, service types, mechanics, and service records in an auto service workshop.  

---

## 🛠 Key Features  
CRUD operations for:  
- **Mechanics** (frmMechanic, frmMechanicList)  
- **Vehicle Models** (frmVehicleModel)  
- **Service Types** (frmServiceType, frmServiceTypeList)  
- **Service Records** (frmServiceRecord)  

Search:  
- By a single keyword across multiple columns (**frmByOneParam**)  
- By multiple filters and date ranges (**frmByMoreParam**)  

Other:  
- Clear filters and auto-load data on startup  
- Full navigation via **MenuStrip**  

---

## 🗃️ Database Structure  
The application connects to a SQL Server database `VehicleServiceDB` with the following main tables:  

- **Mechanic** (MechanicID, FirstName, LastName, Specialty, Phone)  
- **VehicleModel** (VehicleModelID, Brand, Model, Year)  
- **ServiceType** (ServiceTypeID, Name, BasePrice, Description)  
- **ServiceRecord** – main table that references the others:  
  - Foreign keys to Mechanic, VehicleModel, ServiceType  
  - Includes ServiceDate, FinalPrice, Notes  

---

## 🧾 Stored Procedures  
SQL stored procedures are used throughout the application:  

- `sp_Mechanic_Insert`, `sp_Mechanic_Update`, `sp_Mechanic_Delete`, `sp_GetAllMechanics`  
- `sp_VehicleModel_Insert`, `sp_VehicleModel_Update`, `sp_VehicleModel_Delete`  
- `sp_ServiceType_Insert`, `sp_ServiceType_Update`, `sp_ServiceType_Delete`  
- `sp_ServiceRecord_Insert`, `sp_ServiceRecord_Update`, `sp_ServiceRecord_Delete`, `sp_GetAllServiceRecords`  

---

## ▶️ Installation and Setup  

Clone the repository:  
`git clone https://github.com/yourusername/VehicleServiceApp.git`

---

## 🖼️ Forms Overview
- **`Form1`** / **`Form2`** – basic forms and navigation

- **Mechanics**
  - Manage mechanics (`frmMechanic`, `frmMechanicList`)

- **Vehicles**
  - Manage vehicle models (`frmVehicleModel`)

- **Service Types**
  - Manage service types (`frmServiceType`, `frmServiceTypeList`)

- **Service Records**
  - Manage service records with related data (`frmServiceRecord`)

- **Support**
  - Search by one parameter
    - Search by single keyword across all relevant fields (`frmByOneParam`)

  - Search by multiple parameters
    - Advanced search using multiple filters and date ranges (`frmByMoreParam`)
 ---

## ⚙️ Requirements

- Visual Studio with .NET Framework 4.8

- SQL Server (Express or higher)

- Microsoft Excel (optional – for exporting data if implemented)
