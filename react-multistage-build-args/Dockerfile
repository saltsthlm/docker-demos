# Stage 1: build the site with Node
FROM node:24-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .

# Vite reads VITE_* variables while it builds and writes their values into
# the JavaScript files. The build argument has to exist before `npm run build`.
ARG VITE_GREETING
ENV VITE_GREETING=$VITE_GREETING
RUN npm run build

# Stage 2: serve the result with nginx
FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
