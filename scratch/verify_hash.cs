using System;
using BCrypt.Net;

var password = "Admin@123";
var hash = "$2a$11$n11oKezDxRertiquy12BneZpMG9WQW7SwpANr.pb21JpC/cqye.gy";

bool isValid = BCrypt.Net.BCrypt.Verify(password, hash);
Console.WriteLine($"Password: {password}");
Console.WriteLine($"Hash: {hash}");
Console.WriteLine($"Is Valid: {isValid}");
