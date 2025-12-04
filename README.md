# budget-tracker-be
This project is backend for an online tool to maintain in easy way budgets without any fancy features. It is build in .NET 8 using EntityFreamework with technique `code-first approach` to create database. It provides RESTful APIs to manage budgets, payments, incomes and categories. 

# RESTful API packages 
<div align="center">
  <table style="width:100%">
    <tr align="center">
      <td>Package name</td>
      <td>Package version</td>
    </tr>
   <tr>
      <td>Microsoft.EntityFrameworkCore</td>
      <td align="center">8.0.11</td>
    </tr>
   <tr>
      <td>Microsoft.EntityFrameworkCore.SqlServer</td>
      <td align="center">8.0.11</td>
    </tr>
   <tr>
      <td>Microsoft.EntityFrameworkCore.Tools</td>
      <td align="center">8.0.11</td>
    </tr>
   <tr>
      <td>Swashbuckle.AspNetCore</td>
      <td align="center">6.2.3</td>
    </tr>
   <tr>
      <td>Microsoft.AspNetCore.Authentication.JwtBearer</td>
      <td align="center">8.0.21</td>
    </tr>
    <tr>
      <td>Newtonsoft.Json</td>
      <td align="center">13.0.3</td>
    </tr>
    <tr>
      <td>Otp.NET</td>
      <td align="center">1.4.0</td>
    </tr>
    <tr>
      <td>RazorLight</td>
      <td align="center">2.3.1</td>
    </tr> 
    <tr>
      <td>QRCoder</td>
      <td align="center">1.7.0</td>
    </tr>
    <tr>
      <td>Serilog.AspNetCore</td>
      <td align="center">9.0.0</td>
    </tr>
    <tr>
      <td>Serilog.Sinks.Elasticsearch</td>
      <td align="center">9.0.3</td>
    </tr>
    <tr>
      <td>Serilog.Enrichers.Environment</td>
      <td align="center">3.0.1</td>
    </tr>
    <tr>
      <td>Serilog.Enrichers.Thread</td>
      <td align="center">4.0.0</td>
    </tr>
    <tr>
      <td>Swashbuckle.AspNetCore</td>
      <td align="center">6.6.2</td>
    </tr>
    <tr>
      <td>Swashbuckle.AspNetCore.Annotations</td>
      <td align="center">7.1.0</td>
    </tr>
    <tr>
      <td>MailKit</td>
      <td align="center">4.14.1</td>
    </tr>
  </table>
</div>

# Test packages
<div align="center">
  <table style="width:100%">
    <tr align="center">
      <td>Package name</td>
      <td>Package version</td>
    </tr>
   <tr>
      <td>Microsoft.AspNetCore.Mvc.Testing</td>
      <td align="center">8.0.11</td>
    </tr>
    <tr>
      <td>Microsoft.Data.SqlClient</td>
      <td align="center">1.4.0</td>
    </tr>
   <tr>
      <td>Microsoft.AspNetCore.Authentication.JwtBearer</td>
      <td align="center">8.0.21</td>
    </tr>
    <tr>
      <td>Microsoft.AspNetCore.Http</td>
      <td align="center">2.3.0</td>
    </tr>
    <tr>
      <td>Microsoft.EntityFrameworkCore.InMemory</td>
      <td align="center">8.0.11</td>
    </tr> 
    <tr>
      <td>Microsoft.NET.Test.Sdk</td>
      <td align="center">17.8.0</td>
    </tr>
    <tr>
      <td>Otp.NET</td>
      <td align="center">1.4.0</td>
    </tr>
    <tr>
      <td>xunit</td>
      <td align="center">2.9.3</td>
    </tr>
    <tr>
      <td>xunit.runner.visualstudio</td>
      <td align="center">2.8.2</td>
    </tr>
    <tr>
      <td>FluentAssertions</td>
      <td align="center">7.0.0</td>
    </tr>
  </table>
</div>

# Getting Started
## Prerequisites
 - You should have created MS SQL database (locally or not)
 - You should have installed .NET 8 SDK
 - You should have connection string for `AuthorizationDbContext` and `MainDbContext`

## How to run
3) Open `Package Manager Console`
4) In `appsettings.json` add connection strings for `ConnectionStrings.AuthorizationDb` and `ConnectionStrings.MainDb`
5) Type command `update-database --context MainDbContext` and press `enter`
6) Type command `update-database --context AuthorizationDbContext` and press `enter`
8) Run project using `Shift + F10` combination

At this point you should have created database ready to use. 
