FROM node:22-alpine AS build
WORKDIR /app

COPY ai-email-generator-ui/package*.json ./
RUN npm ci

COPY ai-email-generator-ui/ .
RUN npm run build -- --configuration=docker

FROM nginx:alpine
COPY --from=build /app/dist/ai-email-generator-ui/browser /usr/share/nginx/html

EXPOSE 80