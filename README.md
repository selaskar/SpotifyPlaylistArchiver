# Online Profile Archiver

Currently available on Android and Windows.

## Spotify Playlist Archiver

Fetches the favorite songs and albums of the user from Spotify, and saves them to a personal database to track their personal catalog over time.

### To-Does

- [ ] User's followed artists will be fetched, too.
- [ ] Create unique indices around Spotify id columns

## Data Privacy

* The application has no backend systems. All operations take place on the client application. The data is saved on the user's choice of personal database.

## Responsibility

* The application has a read-only access to the user's Spotify account. You can always revoke the access from your Spotify account settings.

* The complimentary application (_DbUpdater_) does make schema changes to the pointed database. 
It's the user's sole responsibility to make sure the target database is backed up before running the application.

* The application is provided as-is, and the author is not responsible for any data loss or corruption. Please make sure to back up your database regularly.

## Dev Guidelines

* Fill in the secrets in app settings.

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

## TO-DOES

- [ ] An option to clear the token cache for database authentication.
- [ ] AutoMapper license, or move to a source generator-based mapper.
- [ ] Date/time provider
- [ ] Add Azure Monitor
- [ ] Contacts archiver