# ParcelTrack (starter)

CWEB2302 Web Development II, Common Coursework (Individual).

## Run it
1. Open `ParcelTrack.csproj` in Visual Studio.
2. Package Manager Console: `Update-Database`.
3. F5 (the **http** profile, http://localhost:5420), then open `/parcels`. Five parcels show.

## Demo accounts (made when the app starts)
| Email | Password | Role |
|---|---|---|
| admin@parceltrack.test | Pass123! | Admin |
| staff@parceltrack.test | Pass123! | Staff |

## What the starter already does
- Parcels and Branches tables (a foreign key), seeded, one migration
- Pages: `/parcels`, `/parcels/{id}`, add, edit, delete, `/branches/{id}`
- Identity with Admin and Staff roles: Staff add and edit, only the Admin deletes
- A JSON API at `/api/parcels` (GET, POST, PUT, DELETE) with a DTO. **Not locked yet.**

## My work
Parts A to F are comepleted. 

for the API, I added a JWT token-based authentication system. The API is now locked down so that only authenticated users can access it. Staff can add and edit parcels, while Admin can delete parcels.

for the lifetime of a parcel i used scoped services to calculate the delivery fee based on the weight of the parcel and the distance between the branch and the destination. The delivery fee is calculated when a parcel is created or updated, and it is stored in the database.
why scoped?  one calculator is made per request and shared by everything in that request. It keeps no data between calls it matches the lifetime of the request and is disposed of at the end of the request. It is a good choice for services that are lightweight and stateless, like a delivery fee calculator.

