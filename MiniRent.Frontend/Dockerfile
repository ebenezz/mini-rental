# Build stage
FROM node:18 AS build
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npm run build -- --configuration production

# Serve stage
FROM nginx:alpine
COPY --from=build /app/dist/mini-rent.frontend/browser /usr/share/nginx/html
# You might need a custom nginx.conf to handle Angular routing
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
