call dotnet tool restore

pushd server\Velaro.Messaging
call dotnet ef database update --context MessagingContext --configuration Release --no-build --verbose
call dotnet ef database update --context ConfigContext --configuration Release --no-build --verbose
popd
