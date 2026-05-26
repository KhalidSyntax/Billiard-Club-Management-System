# 🎱 Billiard Club Management System

A desktop application built using **C# and Windows Forms**, designed to manage billiard tables efficiently using modern **Object-Oriented Programming (OOP)** principles and reusable component-based architecture.

This project simulates a real billiard club environment, handling table states, timing, pricing, session management, and daily statistics through a clean and organized user interface.

---

# 🎯 Project Objective

Developed as a learning and practice project using **C# and WinForms**, focusing on:

* Applying Object-Oriented Programming concepts
* Building reusable UI components
* Implementing event-driven communication
* Managing application state professionally
* Creating maintainable desktop application architecture

---

# 🧩 Key Features

* 🎮 Multiple Table Management (9 Tables)

* 🔄 Professional Table State Handling

  * Free
  * Running
  * Paused
  * Finished

* ⏱️ Real-Time Independent Timer System

* 🕒 Time In Tracking

* ⌛ Duration & Remaining Time Display

* 💰 Fixed Price System Based on Selected Duration

* 🔐 Smart Button State Management

* 📊 Daily Club Summary

  * Online Tables
  * Selected Tables
  * Total Customers Today
  * Total Income Today

* 🧼 Automatic Table Reset

  * Clear Player Name
  * Reset Time Selection
  * Reset Price & Counters

* 🧱 Reusable Custom UserControls

* ⚡ Event-Driven Architecture

* 🔄 Dynamic Table Generation Using FlowLayoutPanel

---

# 🔄 Refactoring Journey

## Version 1

The original version of the project was built using a traditional WinForms approach where all UI controls and application logic were handled directly inside the main form.

While functional, the architecture relied heavily on repeated controls and centralized logic.

---

## Version 2

The project was fully refactored into a scalable and maintainable architecture using:

* Reusable UserControls
* Event-driven communication
* Dynamic table generation
* Better separation of concerns
* Cleaner code organization
* Independent table management

This refactoring significantly improved the application's maintainability, scalability, and overall software design quality.

---

# 🧱 Architecture Improvements

## ✅ UserControls

Each billiard table is implemented as an independent reusable `UserControl` responsible for:

* Timer handling
* Table state management
* UI updates
* Start / Pause / Stop behavior
* Raising custom events

---

## ✅ Event-Driven Design

The application uses custom events for clean communication between controls and the main form.

### Events Used

* `TableStarted`
* `TableCompleted`

This reduces coupling between components and improves maintainability.

---

## ✅ Dynamic Table Creation

Tables are dynamically generated using a `FlowLayoutPanel`, eliminating repetitive UI code and making the application easier to scale.

---

## ✅ Separation of Concerns

The application separates responsibilities into dedicated classes:

* `Table`
* `ClubSummary`
* `BilliardTableControl`
* `Form1`
* `TableState`

This results in cleaner and more maintainable architecture.

---

# 🧠 OOP Design Overview

## 🔹 Table

Handles all table-related business logic:

* Player name
* Remaining time
* Played time
* Price management
* State transitions
* Timer updates

---

## 🔹 TableState (Enum)

Defines table states clearly:

* `Free`
* `Running`
* `Paused`
* `Finished`

---

## 🔹 ClubSummary

Manages club-wide statistics:

* Online tables
* Active tables
* Total customers
* Total income

---

## 🔹 BilliardTableControl

A reusable custom UserControl responsible for:

* Managing a single table
* Handling independent timers
* Updating UI dynamically
* Managing table interactions
* Raising events to the main form

---

## 🔹 Form1

Responsible only for:

* Creating table controls dynamically
* Listening to control events
* Updating summary statistics
* Managing overall application layout

---

# 🖥️ User Interface

* Clean WinForms layout

* Dynamic reusable table controls

* Color-coded table states

  * 🟢 Running
  * 🟡 Paused
  * 🟠 Finished
  * 🟢 Free

* Responsive table layout using `FlowLayoutPanel`

* Professional time formatting

* Dynamic button behavior

* Automatic UI updates

---

# 🎬 Demo Video

📺 Short YouTube Demo Video:

https://youtu.be/IUf2ymKEUxw

---

# 🛠️ Technologies Used

* C#
* Windows Forms (WinForms)
* .NET Framework
* Object-Oriented Programming (OOP)
* Event-Driven Programming
* Custom UserControls

---

# 🚀 Future Improvements

Potential future upgrades:

* Database integration
* Session history logging
* Statistics dashboard
* Dark mode UI
* Authentication system
* Sound effects
* Export reports
* Advanced pricing system

---

# 👨‍💻 Developer

## KhalidSyntax

C# Developer | OOP & Desktop Applications

### 🔗 LinkedIn

https://www.linkedin.com/in/khalidamri/

### 💻 GitHub

https://github.com/KhalidSyntax

---

# ⭐ Notes

This project was built for learning, practice, and portfolio purposes with strong focus on:

* Clean architecture
* Reusability
* Event-driven design
* State management
* Maintainable WinForms development

The project demonstrates the evolution from a traditional WinForms implementation into a reusable component-based desktop application architecture.