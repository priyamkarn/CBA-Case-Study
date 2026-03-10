## API
| Method | Endpoint                        | Auth Required | Role    |
|--------|---------------------------------|---------------|---------|
| POST   | `/auth/login`                   | No            | —       |
| POST   | `/auth/register`                | Yes           | ADMIN   |
| POST   | `/assignments/create`           | Yes           | ADMIN   |
| GET    | `/assignments/all`              | Yes           | Any     |
| POST   | `/assignments/submit`           | Yes           | STUDENT |
| POST   | `/assignments/mark`             | Yes           | ADMIN   |
| GET    | `/user/profile`                 | Yes           | Any     |
| GET    | `/api/external/posts`           | Yes           | Any     |
| GET    | `/api/external/posts/{id}`      | Yes           | Any     |
| GET    | `/api/external/posts/user/{id}` | Yes           | Any     |
| GET    | `/actuator/health`              | No            | —       |
## Run
dotnet restore
dotnet run
The API will be available at `https://localhost:5001` and Swagger UI at `/swagger`.
### Workflow
admin login

{"username":"admin","password":"admin123"}

register body
{
    "username": "student1",
    "email": "student1@test.com",
    "password": "pass123",
    "role": "STUDENT"
}
assignment create

{
    "title": "Math Assignment 1",
    "questions": [
        "What is 2 + 2?",
        "What is the square root of 16?",
        "Solve for x: 2x + 4 = 10"
    ]
}

submit assignment
{
    "assignmentId": 1,
    "answers": [
        "4",
        "4",
        "x = 3"
    ]
}


marks update

{
    "solutionId": 1,
    "marks": 85
}

now in mysql
SELECT * FROM user_db.solutions;