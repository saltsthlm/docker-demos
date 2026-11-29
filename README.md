# Docker demos

Demos for `03-docker.md`. One tiny ASP.NET app (`MyApp`), used by all five:

- `GET /` returns "Hello from Docker!"
- `GET /visits` counts visits in PostgreSQL. Without a database it answers
  `503 No database available`, which is expected until demo 5.

Files: `Dockerfile` (single stage), `Dockerfile.multistage`, `.dockerignore`,
`docker-compose.yml`, `docker-compose.volumes.yml`.

Ports 8080 and 5432 are used: stop other demos first.

## 1. Create a Dockerfile and `docker build`

Slides: "Dockerfile", "Layers", "Building the image", ".dockerignore". Type the
`Dockerfile` live (the finished one is here), then:

```bash
docker build -t dotnet-example .
docker images
```

Rebuild after touching only `Program.cs` to show the cached layers.

```bash
docker rmi dotnet-example dotnet-multistage
docker builder prune -af
docker build -t dotnet-example .
```

## 2. Multistage build

Slide: "Multistage builds".

```bash
docker build -f Dockerfile.multistage -t dotnet-multistage .
docker images | grep dotnet-
```

About 980 MB for `dotnet-example` against 260 MB for `dotnet-multistage`.

## 3. Run the image

Slides: "Running the image", "Useful docker commands".

```bash
docker run -p 8080:8080 -d --name demo-run dotnet-example
docker ps
curl localhost:8080
curl -i localhost:8080/visits        # 503: no database yet
docker logs demo-run
docker exec -it demo-run /bin/bash
docker stop demo-run
docker rm demo-run
```

## 4. docker-compose

Slides: "docker-compose.yml", "Useful docker compose commands".

```bash
docker compose build
docker compose up                    # Ctrl+C, or use up -d
docker compose down
```

## 5. docker-compose with volumes

Slides: "Another docker-compose example", "Volumes". The database data lives in
`./data` on your machine.

```bash
docker compose -f docker-compose.volumes.yml up -d --build
curl localhost:8080/visits           # Visit number 1
curl localhost:8080/visits           # Visit number 2
docker compose -f docker-compose.volumes.yml down
docker compose -f docker-compose.volumes.yml up -d
curl localhost:8080/visits           # Visit number 3: the data survived
ls data
```

To show the opposite, `down`, delete `./data`, and `up` again: back to 1.

## Reset

```bash
docker compose -f docker-compose.volumes.yml down
rm -rf data
docker rm -f demo-run
```
