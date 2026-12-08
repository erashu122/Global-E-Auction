var app = angular.module('myApp', []);
app.controller('auctCtrl', function ($scope, $filter, $http) {
    $http.get("").then(
        function (response) { },
        function erroCallBack(response) { }
    );
});