# Spotify Playlist Archiver

Fetches favorite songs, albums and artists of users, and saves them to a personal database to track the catalog over time.

## Dev Guidelines

* Fill in the secrets in app settings.

* When using 'Active Directory Default' for SQL authentication option in the connection string,
make sure to set the preferred account under 'Azure Service Authentication' setting in Visual Studio to authenticate with Azure SQL Server databases.
Note that that option dictates the account used, even when VS is not open.

* The other available options are 'Active Directory Interactive' (on Windows) and 'Active Directory Device Code Flow' (on Android).

* Use `DbUpdater` project to **create migrations** and update database.
EF Core's design-time tools don't do well with MAUI projects.

* For wireless Android debugging, use below commands:
```
adb pair <IP address>:<port>
adb connect <IP address>:<port>
```

## TO-DOES

- [ ] User's saved albums and followed artists will be fetched, too.
- [ ] An option to clear the token cache for database authentication.
- [ ] AutoMapper license
- [ ] Make the database design multi-tenant.
- [ ] Date/time provider
- [ ] Create unique indices around Spotify id columns