
# Swiss Army Knife — Penetration Testing Toolkit

## CHAPTER 1: INTRODUCTION

### 1.1 Background

Web applications power modern life—banking, healthcare, shopping, communication, and government services all depend on them. This dependence creates a massive attack surface for hackers who constantly seek vulnerabilities to steal sensitive data such as passwords, credit card numbers, and business secrets. Web application security testing—where experts probe their own systems to find weaknesses before attackers do—has become essential for every organization.

Security professionals rely on specialized tools to test websites, networks, and servers for vulnerabilities. However, using these tools individually presents several significant challenges:

|   Problem   |    Description  |
|---|---|
|   1. Tool Overload    |	Testers juggle 10–15 tools per project, each with unique installation and configuration steps   |
|   2. Dependency Conflicts |	Different tools require conflicting versions of languages and libraries (e.g., Python 2.7 vs 3.8)   |
|   3. Steep Learning Curve	    |   Complex command-line interfaces intimidate beginners and slow down experienced users    |
|   4. Scattered Resources	|   Tools are spread across GitHub, personal sites, and forums—difficult to find and compare    |
|   5. Outdated Versions	|   Users remain unaware of updates, continuing with buggy or insecure tool versions    |
|   6. No Centralized Execution |	No single application exists for running multiple security tools from one interface—users must download, install, and configure each tool locally   |

### 1.2 Problem Statement


Security testers currently must install, configure, and learn numerous separate tools, each with its own dependencies and command-line syntax. There is no single desktop application that centralizes tool execution, stores scan results in a structured database, enforces role-based access, and provides reporting and auditability. This fragmentation increases setup time, discourages beginners, and makes results difficult to compare or trace over time.


## CHAPTER 2: USER STORY

### 2.1 Overview

This chapter presents the user stories that capture the functional requirements of SwissArmyKnife, a desktop security toolkit built with C#/.NET and backed by Microsoft SQL Server. The system supports five roles—Admin, PremiumUser, RegularUser, Viewer, and ToolManager—and provides authentication, network/web/SSH scanning, scan history and analytics, report generation and export, scheduled scans, tool configuration, user management, and audit logging.

## CHAPTER 3: DATABASE DESIGN

## 3a. ER Diagram

### 3a.1 Overview

The SwissArmyKnife database is implemented in Microsoft SQL Server and is named `SwissArmyKnife`. It consists of 14 tables that store user accounts, roles, scan executions, scan results, reports, configurations, schedules, and audit records. The ER diagram illustrates the entities, their attributes, primary keys, foreign keys, and the cardinalities between them.

![Diagram description](./img/er-diagram.svg)
