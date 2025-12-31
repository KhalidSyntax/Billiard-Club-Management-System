# 🎱 Billiard Club Management System

A desktop application built using **C# and Windows Forms**, designed to manage billiard tables efficiently using **Object-Oriented Programming (OOP)** principles.

This project simulates a real billiard club environment, handling table states, timing, pricing, and daily statistics through a clean and organized user interface.

---

## 🎯 Project Objective

Developed as a **learning and practice project** using **C# and Windows Forms**, focusing on:

* Applying Object-Oriented Programming concepts
* Managing application state professionally
* Building structured and maintainable WinForms applications

---

## 🧩 Key Features

* 🎮 **Multiple Table Management (9 Tables)**
* 🔄 **Professional State Handling**

  * Free
  * Running
  * Paused
  * Finished
* ⏱️ **Real-Time Timer System**
* 🕒 **Time In Tracking**
* ⌛ **Duration & Remaining Time Display**
* 💰 **Fixed Price System (Based on Selected Duration)**
* 🔐 **Smart Button Locking Based on Table State**
* 📊 **Daily Club Summary**

  * Online Tables
  * Selected Tables
  * Total Customers Today
  * Total Income Today
* 🧼 **Automatic UI Reset After Stop**

  * Clear Player Name
  * Clear Time Choice
  * Reset Price & Time

---

## 🧠 OOP Design Overview

### 🔹 `Table`

Handles all table-related logic:

* Player name
* Remaining & played time
* Table state
* Start / Pause / Stop behavior
* Timer tick updates

### 🔹 `TableState` (Enum)

Defines table states clearly:

* `Free`
* `Running`
* `Paused`
* `Finished`

### 🔹 `ClubSummary`

Manages club-wide statistics:

* Online tables
* Active tables
* Total customers
* Total income

### 🔹 `Form1`

Responsible for:

* UI initialization
* Event handling
* Connecting UI with business logic
* Updating UI safely and efficiently

---

## 🖥️ User Interface

* Clean WinForms layout
* Color-coded table states:

  * 🟢 Running
  * 🟡 Paused
  * 🟠 Finished
  * 🟢 Free
* Time displayed in a professional format:

  * `00:05` instead of `0:5`
* Pause button dynamically switches between **Pause / Resume**

---

## 🎬 Demo Video

📺 **Short YouTube Demo Video**
Showcasing the application UI, table states, and live timer behavior:

```
https://youtu.be/IUf2ymKEUxw
```

---

## 🛠️ Technologies Used

* C#
* Windows Forms (WinForms)
* Object-Oriented Programming (OOP)
* .NET Framework

---

## 👨‍💻 Developer

**KhalidSyntax**
C# Developer | OOP & Desktop Applications

🔗 **LinkedIn**
[https://www.linkedin.com/in/khalidamri/](https://www.linkedin.com/in/khalidamri/)

💻 **GitHub**
[https://github.com/KhalidSyntax](https://github.com/KhalidSyntax)

---

## ⭐ Notes

This project was built for **practice, learning, and portfolio purposes**, with a strong focus on clean architecture, state management, and real-world desktop application logic.

---