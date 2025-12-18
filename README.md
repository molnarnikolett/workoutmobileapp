# Dance Practice Tracker

Dance Practice Tracker is a mobile application designed to help dancers track,
organize and review their practice sessions in a simple and structured way.

The app allows users to record daily dance practices by specifying the practiced
exercise or choreography, duration, perceived difficulty and optional notes.
All entries are stored locally and can be reviewed later.

## Technologies & Architecture
- C#
- .NET
- MVVM architecture
- SQLite (local database)
- Data Binding

## Application Structure
The project follows the MVVM architectural pattern.

- **Model layer**  
  Contains data models, validation and business logic, as well as data persistence logic.
- **ViewModel layer**  
  Handles application state, commands and data binding between the UI and the models.
- **View layer**  
  Implements the UI using data binding and navigation between screens.

## Features
- Record daily dance practice sessions
- Store practiced choreography/exercise, duration and difficulty
- Add optional notes to practice entries
- Dashboard with summarized information (e.g. recent practices, weekly practice time)
- Practice log with a list of recorded entries
- Detailed view for each practice entry
- Add new practice sessions via a dedicated screen
- Local data persistence using SQLite

## Additional Implemented Concepts
- SQLite-based persistence layer
- Camera integration for attaching images to practice entries
- Image upload and handling
- Use of value converters in data binding
- Use of DataTriggers in the UI layer
- Basic error handling and input validation

## Navigation
The application consists of four main dynamic pages:
- Dashboard
- Practice Log
- Practice Details
- Add New Practice

Navigation is handled via a simple and clear menu structure.

## Purpose
This project was created as part of a university coursework assignment.
The main goal was to practice mobile application development using C#,
the MVVM pattern, local data persistence and data binding.
