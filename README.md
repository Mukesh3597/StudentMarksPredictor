# Student Marks Predictor

## Project Overview

This project predicts student placement salary based on CGPA and internships using Machine Learning.

The project is developed using:

* ASP.NET Core MVC (C#)
* Python Machine Learning
* SQL Server
* ADO.NET

---

## Technologies Used

* C#
* ASP.NET Core MVC
* Python
* scikit-learn
* SQL Server
* HTML
* CSS

---

## Project Flow

1. User enters CGPA and internships
2. ASP.NET sends data to Python model
3. Python predicts salary
4. Result is displayed on screen
5. Data can be stored in SQL Server

---

## Machine Learning Algorithm

Linear Regression Algorithm is used for prediction.

---

## Folder Structure

```text
WebApp/
│
├── Controllers/
├── Models/
├── Views/
├── Python/
│   ├── train.py
│   ├── predict.py
│   ├── model.pkl
│   └── Placement.csv
│
└── Program.cs
```

---

## How to Run Project

### Install Python Packages

```bash
pip install pandas scikit-learn
```

### Train Model

```bash
python train.py
```

### Run ASP.NET Project

```bash
dotnet run
```

---

## Author

Mukesh
