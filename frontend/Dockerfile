# Fase 1: de React-app bouwen met Node (npm ci + vite build -> map dist/)
FROM node:24-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build

# Fase 2: alleen de gebouwde bestanden serveren met nginx
FROM nginx:1.29-alpine
# nginx vult ${BACKEND_URL} in deze template in bij het starten van de container
COPY nginx.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80