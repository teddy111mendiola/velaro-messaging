pushd messenger
call yarn
call yarn add git+https://github.com/velaro/velaro-shared.git#main
call yarn build
popd
