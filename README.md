# Online Profile Archiver

Backs up user-generated data from supported online platforms.
Currently, supports one platform for each media type (e.g., music, movies and TV shows).

Currently available on Android and Windows.

## Spotify Playlist Archiver

Fetches the favorite songs and albums of the user from Spotify, and saves them to a personal database to track their personal catalog over time.

### To-Does

- [ ] Create unique indices around Spotify id columns
- [ ] Define cascading rules.

## Data Privacy

* The application has no backend systems. All operations take place on the client application. The data is saved on the user's choice of personal database.

## Responsibility

* The application has a read-only access to the user's Spotify account. You can always revoke the access from your Spotify account settings.

* The complimentary application (_DbUpdater_) does make schema changes to the pointed database. 
It's the user's sole responsibility to make sure the target database is backed up before running the application.

* The application is provided as-is, and the author is not responsible for any data loss or corruption. Please make sure to back up your database regularly.

## Dev Guidelines

* Fill in the secrets in app settings.

* A note about the `TrackedEntity`. 
The added and removed date fields are not intended to be audit logs of this system.
Their primal goal is to reflect the actions on the external systems (e.g., date of adding a song to the liked songs playlist on Spotify). 
When they are not provided from the external system, they are substituted with the current date/time of the archival operation.

### Database Access

* When using 'Active Directory Default' for SQL authentication option in the connection string,
make sure to set the preferred account under 'Azure Service Authentication' setting in Visual Studio to authenticate with Azure SQL Server databases.
Note that that option dictates the account used, even when VS is not open.

* The other available AD options are 'Active Directory Interactive' (Windows-only) and 'Active Directory Device Code Flow'.

* You can use SQL Server authentication, too.

* Use `DbUpdater` project to **create migrations** and update database.
EF Core's design-time tools don't do well with MAUI projects.

### Debugging

* For wireless Android debugging, use below commands:
```
adb pair <IP address>:<port>
adb connect <IP address>:<port>
```

* For Android emulators (and devices?) to access services (such as db server) on host machine:
```
adb reverse tcp:1433 tcp:1433
```

## To-Does

- [ ] An option to clear the token cache for database authentication.
- [ ] AutoMapper license, or move to a source generator-based mapper.
- [ ] Date/time provider
- [ ] Add Azure Monitor
- [ ] Contacts archiver
- [ ] Cascade options overhaul

## Roadmap

* Fetch users' followed artists on Spotify, too.

* Fetch custom lists from Trakt.

* Catalogs (eg., music and media libraries) can be generalized to support gathering same type of info from multiple platforms.
As an initial step, `ExternalTrackedEntity` needs to hold platform identifier in addition to the external id on that platform.
