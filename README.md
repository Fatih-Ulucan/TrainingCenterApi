# Training Center Management API

This is an ASP.NET Core Web API developed to manage classroom reservations.

## Features
- **Rooms Management:** Create, read, update, and delete classrooms.
- **Reservations Management:** Handle room bookings with strict business rules.
- **Data Storage:** In-memory static lists (No database required for this stage).
- **Validation:** Automatic validation for required fields and capacity.

## Business Rules Implemented
- **No Overlapping:** The system prevents multiple reservations for the same room at the same time (409 Conflict).
- **Active Room Check:** Reservations can only be made for active rooms.
- **Logical Timing:** EndTime must be later than StartTime.
- **Safe Deletion:** Rooms with future reservations cannot be deleted.

## How to Test
1. Run the application in Rider/Visual Studio.
2. Use Postman to send requests to `http://localhost:5295/api/rooms`.
