# 1638 - Grand Strategy Simulation

A historical grand strategy game prototype developed in Unity and C#, set in early modern Europe during the 17th century.

The project explores political territory management, interactive map editing, and data-driven simulation systems.

## Project Overview

The long-term objective is to develop a strategy game focused on early modern warfare, diplomacy, territorial administration, and political development.

Current development focuses on building the underlying map editor, data management systems, and software architecture that will support future gameplay mechanics.

## Implemented Features

- Interactive texture-based political map editor.
- Province creation and color-based territory identification.
- State creation and province ownership management.
- JSON-based province data storage and retrieval.
- Modular components for handling user input, map editing, and territory data.
- Interactive map navigation.

## Technologies

- C#: core programming and system logic.
- Unity Engine: game engine and rendering.
- JSON: data serialization and persistence.
- Git & GitHub: version control.

## System Architecture

The project separates responsibilities across several main scripts:

- **pixelPainter:** handles user input and texture-based map editing.
- **provinceManager:** stores and retrieves province information using JSON.
- **statePainter:** handles state creation and province ownership.
- **province:** provides the template for province objects.
- **interfaceHandler:** coordinates user interface interactions.

## Development Roadmap

- [x] Interactive province editor
- [x] Province data generation
- [x] State creation and territory assignment
- [x] JSON data persistence
- [ ] Administrative hierarchy and district management
- [ ] Army movement and pathfinding
- [ ] Terrain-based movement mechanics
- [ ] Settlement and economic systems
- [ ] Diplomacy and warfare mechanics

## Project Status

This project is currently under active development as an independent software engineering and game development project.

It focuses on developing scalable systems, improving software architecture, and exploring the technical challenges of historical strategy simulations.

## Image Examples

### 1 - Province Map Example

Within the game, **provinces** are the smallest unit in the game's administrative scale: the fundamental building block of the map. The image shows Europe in 1638 with historically accurate provinces as independent states regardless of their allegiance.

The province map provides the system with an established conquerable unit. In the future, the game will also support diplomatic and treaty stipulations which can partition and create new provinces in order to augment historically accurate reasons for land claims and legitimacy.

<img width="1573" height="881" alt="image" src="https://github.com/user-attachments/assets/6a5099d7-886f-4daf-829b-a80cc9523dd8" />


### 2 - State Map Example

This image depicts portions of Europe as it was in 1638. This map is different than ***1 - Province Map*** because it groups provinces into centralized **states**. States are created by applying a new state color over the pixels of owned provinces. States can own multiple provinces.

<img width="1591" height="900" alt="image" src="https://github.com/user-attachments/assets/5b543859-2e57-43a1-ad16-4f02c55d41fb" />

### 3 - Province Editor Example

This is the province editor. Current editable province properties are their name and feudal rank. More properties will be editable in the future. When the **submit** button is clicked, the province data is updated and serialized into a JSON file, allowing changes to persist across application sessions.

<img width="1572" height="878" alt="image" src="https://github.com/user-attachments/assets/dc79ca2b-1c2d-4bc8-9973-ad3f2805b004" />

<img width="477" height="536" alt="image" src="https://github.com/user-attachments/assets/73abaa0b-892e-44f9-9861-5891cb9582d7" />

## Download Instructions

1. Clone or download this repository.
2. Open Unity Hub.
3. Select Add Project from Disk.
4. Navigate to the downloaded project folder.
5. Open the project using the compatible Unity Editor version.
6. Open the main scene and enter Play Mode.
