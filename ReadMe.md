# URL Shortener API

A simple URL shortening service built with **ASP.NET Core**, **PostgreSQL**, and **Entity Framework Core**.

## Features

* Create short links
* Custom short codes
* Redirect to original URL
* Click tracking
* Link expiration
* Statistics endpoint
* Docker support

## Tech Stack

* C#
* ASP.NET Core
* Entity Framework Core
* PostgreSQL
* Docker
* Swagger

## API Endpoints

Create short URL

POST /Url/shorten

Example request:

{
"url": "https://google.com",
"customCode": "google"
}

Redirect

GET /{code}

Statistics

GET /Url/stats/{code}

Get all links

GET /Url

## Run with Docker

docker compose up

API will be available at:

http://localhost:5000/swagger

## Author

Student backend project created for learning purposes.
