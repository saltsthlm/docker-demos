# Docker demos

Demos for `01-docker.md`. The first five use one tiny ASP.NET app (`MyApp`) in
the `dotnet-app/` folder, so `cd dotnet-app` before running their commands:

- `GET /` returns "Hello from Docker!"
- `GET /visits` counts visits in PostgreSQL. Without a database it answers
  `503 No database available`, which is expected until demo 5.

Files in `dotnet-app/`: `Dockerfile` (single stage), `Dockerfile.multistage`, `.dockerignore`,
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

## More compose demos

Each of these folders is a self-contained demo with its own
`docker-compose.yml`, and the commands to run are in the comments at the top of
that file. They use ports 5432, 8080, or 5173, so run one at a time and stop
the previous one first.

| Folder | Shows |
| :--- | :--- |
| `named-volume/` | PostgreSQL with a named volume. `down` keeps the data, `down -v` removes it. |
| `bind-mount/` | PostgreSQL with bind mounts: data in `./data` and an `init.sql` from the host. |
| `env-variables/` | Variables from `.env` passed to PostgreSQL and to a tiny ASP.NET API (`${...}` interpolation and `docker compose config`). |
| `vite-dev/` | A Vite (React) dev server in a container with hot reload. Only a compose file, no Dockerfile. |
| `dotnet-dev/` | An ASP.NET app running with `dotnet watch` in the SDK image, with hot reload. Only a compose file, no Dockerfile. |
| `react-multistage-build-args/` | A React app built in a Node stage and served by nginx in a second stage, with a `VITE_GREETING` build argument that comes from `.env` through the compose file. It is baked in at build time, so changing it needs `--build`. |

## Reset

```bash
docker compose -f docker-compose.volumes.yml down
rm -rf data
docker rm -f demo-run
```

For the folders above, run `docker compose down -v` in each one, and delete its
`data` folder (`bind-mount/`).
