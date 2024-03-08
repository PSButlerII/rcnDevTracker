# Final Capstone

## Project Name

ReconDevTracker is a C#-based application designed to help track,modify,and create projects while also adding the ability communicate with team members and customers in real time.

## Features

- ASP.net MVC
- SignalR Chat
- Google Calendar
- Monaco editor
- Image editor
- 

## Requirements

- Java 11

## Installation

# Clone the repository:

1. ```sh 
      git clone https://github.com/yourusername/the-repo-name.git

2. ```sh 
  

## Database

Inside the `<project-root>/database/` directory, you'll find an executable Bash script (`.sh` file) and several SQL
scripts (`.sql` files). These can be used to build and rebuild a PostgreSQL database for the capstone project.

From a terminal session, execute the following commands:

```
cd <project-root>/database/
./create.sh
```

This Bash script drops the existing database, if necessary, creates a new database named `final_capstone`, and runs the
various SQL scripts in the correct order. You don't need to modify the Bash script unless you want to change the
database name.

Each SQL script has a specific purpose as described here:

| File Name    | Description                                                                                                                                                                                                            |
|--------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `data.sql`   | This script populates the database with any static setup data or test/demo data. The project team should modify this script.                                                                                           |
| `dropdb.sql` | This script destroys the database so that it can be recreated. It drops the database and associated users. The project team shouldn't have to modify this script.                                                      |
| `schema.sql` | This script creates all of the database objects, such as tables and sequences. The project team should modify this script.                                                                                             |
| `user.sql`   | This script creates the database application users and grants them the appropriate privileges. The project team shouldn't have to modify this script. <br /> See the next section for more information on these users. |

### Database users

The database superuser�meaning `postgres`�must only be used for database administration. It must not be used by
applications. As such, two database users are created for the capstone application to use as described here:

| Username                 | Description                                                                                                                                                                                                                                                                            |
|--------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `final_capstone_owner`   | This user is the schema owner. It has full access�meaning granted all privileges�to all database objects within the `capstone` schema and also has privileges to create new schema objects. This user can be used to connect to the database from PGAdmin for administrative purposes. |
| `final_capstone_appuser` | The application uses this user to make connections to the database. This user is granted `SELECT`, `INSERT`, `UPDATE`, and `DELETE` privileges for all database tables and can `SELECT` from all sequences. The application datasource has been configured to connect using this user. |

## Spring Boot

Note: Spring Boot has been configured to run on port `9000` for this project. You might be used to port `8080` from
earlier in the cohort, but it's changed so as not to conflict with the Vue server that you'll be running concurrently.

### Datasource

A Datasource has is configured in `/src/resources/application.properties`. It connects to the database using
the `capstone_appuser` database user. You can change the name of this database if you want, but remember to change it
here and in the `create.sh` script in the database folder:

```
# datasource connection properties
spring.datasource.url="Your database url"
spring.datasource.name="Your database name"
spring.datasource.username="your username"
spring.datasource.password="your password"
```

## Testing

### DAO integration tests

`com.techelevator.dao.BaseDaoTests` has been provided for you to use as a base class for any DAO integration test. It
initializes a Datasource for testing and manages rollback of database changes between tests.

`com.techelevator.dao.JdbUserDaoTests` has been provided for you as an example for writing your own DAO integration
tests.

Remember that when testing, you're using a copy of the real database. The schema for the test database is defined in the
same schema script for the real database, `database/schema.sql`. The data for the test database is defined separately
within `/src/test/resources/test-data.sql`.

# API Documentation Overview

This documentation provides a comprehensive overview of the available endpoints within our application, structured to
facilitate easy navigation and understanding of the various functionalities offered. Below is a summary of key sections
and functionalities.

## General Information

- Swagger Version: 2.0
- Title: API Documentation
- Description: Detailed documentation of the API interfaces, covering all endpoints and their functionalities.
- Version: 1.0
- Terms of Service: urn:tos
- License: Apache 2.0 - View License
- Base URL: http://localhost:9000/

## Available Controllers and Endpoints

Our API is categorized into several controllers, each responsible for a different aspect of the application. Below are
the controllers and their descriptions:

```
Authentication Controller
Handles user authentication, including login and user registration processes.

Comments Controller
Manages operations related to comments, such as posting, updating, and deleting comments on forum posts.

Favorites Controller
Allows users to mark or unmark forums as favorites, facilitating quick access to preferred forums.

Forums Controller
Covers the creation, updating, and retrieval of forums, including listing all forums and searching based on keywords.

Post Controller
Responsible for managing posts within forums, including creating new posts, updating, and voting on posts.

Vote Controller
Enables users to upvote or downvote posts, influencing the visibility and ranking of content.

```

```sh
Key Endpoints
GET /: Retrieve popular forums.
GET /favorites/{userId}: Fetch favorite forums by user ID.
POST /forums: Create a new forum.
GET /forums/search: Search forums with a specific keyword.
GET /forums/user/{id}: Get forums created by a specific user.
GET /forums/{forumId}/posts/{postId}/comments: Retrieve all comments for a specific post.
Detailed Endpoint Information
Each endpoint supports various operations, identified by HTTP methods (GET, POST, PUT, DELETE) and detailed in the documentation with their expected parameters, response types, and status codes. For instance, endpoints related to the Forums Controller allow for retrieving all forums, searching by keywords, and managing forums' lifecycle.

For a complete reference of all endpoints, parameters, and response schemas, please refer to the Swagger UI documentation accessible at http://localhost:9000/swagger-ui.html after starting the application.
    
```    

### Vue front end

The Vue front end is located in the `vue` directory. It has its own `README.md` file with instructions for running
the Vue server.

## Usage

The application is a message board. Users can create an account, post messages, and comment on other user's messages.
Users can also vote on messages and comments. The application also allows users to search for messages and comments by
keyword and by the user that posted the message or comment.

## Authors

- Preston Stewart Butler II
- [GitHub](https://github.com/PSButlerII)
- [LinkedIn](https://www.linkedin.com/in/prestonsbutlerii)
- [Portfolio](https://psbutlerii.github.io/)
- [Email](prestonsbutler@gmail.com)
- Contribution: Created the README, created the database insert data, Debug and Developer Support.

- -----

- Your Name
- [GitHub]("add link here with no quotes")
- [LinkedIn]("add link here with no quotes")
- [Portfolio]("add link here with no quotes")
- [Email]("add link here with no quotes")
- Contribution:

- -----

- Your Name
- [GitHub]("add link here with no quotes")
- [LinkedIn]("add link here with no quotes")
- [Portfolio]("add link here with no quotes")
- [Email]("add link here with no quotes")
- Contribution:

- -----

- Your Name
- [GitHub]("add link here with no quotes")
- [LinkedIn]("add link here with no quotes")
- [Portfolio]("add link here with no quotes")
- [Email]("add link here with no quotes")
- Contribution:

## License

This project uses the following license: [MIT License](https://opensource.org/license/mit-0).

## Acknowledgements

- [Tech Elevator](https://www.techelevator.com/)
- [Spring Boot](https://spring.io/projects/spring-boot)
- [Vue](https://vuejs.org/)
- [PostgreSQL](https://www.postgresql.org/)
- [Maven](https://maven.apache.org/)

## Future Work

- Support for other SQL commands.
- Support for other database types.
- Support for other data types.
- Support for adding replies.
- Support for Genres.
- Support for adding triggers.
- Support for adding views.
- Support for adding stored procedures.
- Support for adding functions.
- Support for adding users.
- Support for adding roles.
- Support for adding permissions.
- Support for adding databases.
- Support for adding schemas.