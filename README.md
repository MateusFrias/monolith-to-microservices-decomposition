# Monolith to Microservices Decomposition

This repository contains the practical project developed for my **Final Thesis (TCC)** in the  
**MBA in Software Engineering – University of São Paulo (USP/Esalq)**, which was approved with a score of 9.2/10.

The goal of this work is to **compare different strategies for decomposing a monolithic system into microservices**, analyzing architectural trade-offs, coupling, and performance characteristics.

---

## 🎯 Objective

To evaluate how different decomposition approaches impact a real-world backend system by comparing:

- A **Monolithic Architecture**
- A **Microservices Architecture based on Dataflow**
- A **Microservices Architecture based on Domain-Driven Design (DDD)**

All architectures were implemented from the same business domain and evaluated under similar workload conditions.

---

## 🧩 Implemented Architectures

### 1️⃣ Monolithic Architecture
The original system implemented as a single deployable unit, serving as the baseline for comparison.

📁 `monolith/`

---

### 2️⃣ Microservices – Dataflow-Based Decomposition
Decomposition driven primarily by **data flow and database access patterns**, resulting in coarse-grained services optimized for throughput.

📁 `microservices-dataflow/`

---

### 3️⃣ Microservices – Domain-Driven Design (DDD)
Decomposition guided by **business domains and bounded contexts**, emphasizing separation of concerns, explicit contracts, and service autonomy.

📁 `microservices-ddd/`

---

## 🧪 Performance and Load Testing

Performance tests were executed using **K6**, simulating realistic workloads for:

- Opening service requests (Chamados)
- Processing billing and related operations

Each architecture was tested independently under comparable scenarios.

📁 `performance-tests/`

---

## 📊 Data Loading and Test Preparation

Scripts used to populate databases and prepare the experimental environment are available in:

📁 `data-loading/`

These scripts ensure consistent datasets across all architectural variants.

---

## 🛠️ Technologies and Tools

- **.NET 8**
- **SQL Server**
- **RabbitMQ**
- **K6**
- **Docker** (when applicable)

---

## 📐 Documentation

Architectural diagrams and supporting documentation can be found in:

📁 `docs/`

This includes high-level architecture views and methodological notes used during the experiment.

---

## 🎓 Academic Context

This project was developed as part of the **MBA in Software Engineering** at  
**University of São Paulo – USP/Esalq**, focusing on software architecture, distributed systems, and empirical evaluation of architectural decisions.

---

## 🔗 Repository Purpose

This repository is intended to:
- Support the academic evaluation of the thesis
- Serve as a **practical reference** for software engineers interested in monolith-to-microservices migration
- Demonstrate architectural reasoning, trade-offs, and implementation skills
