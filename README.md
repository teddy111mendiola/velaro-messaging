Setup:

In `client` and `messenger` directories, `cp .env.sample .env.local`. Modify
environment variables in `.env.local` as needed.

Ask another developer for `messaging.development.config` file and paste it in your velaro folder

```
npm i -g azurite
```

Run:

```
./run.bat
```

SMS Setup:

1. Setup Ngrok tunnel:

```
ngrok http https://localhost:5001
```

2. Admin app -> Messaging -> Channels -> SMS -> Add phone number

Migration:

	Create Migration
		In VisualStudio Package Manager Console execute the following command
		Add-Migration <Migration Name> -project Velaro.Messaging -context MessagingContext
		
	Apply Migration
		In the rider terminal execute the following command
		dotnet ef database  update --project Velaro.Messaging --context MessagingContext
