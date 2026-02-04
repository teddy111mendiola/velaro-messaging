pushd server
call dotnet build -c Release
pushd Velaro.Messaging\NodeServices
call yarn
popd