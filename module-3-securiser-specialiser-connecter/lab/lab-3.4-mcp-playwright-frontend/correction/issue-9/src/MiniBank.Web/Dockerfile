# Image du nouveau frontend : construction par Node, service par nginx sans privilège.
# Construire depuis ce dossier : docker build -t minibank/web .

FROM node:24-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY . .
RUN npx ng build --configuration production

FROM nginxinc/nginx-unprivileged:1.31-alpine
# Correctifs des paquets Alpine publiés après l'image de base, puis retour à l'utilisateur sans privilège.
USER root
RUN apk upgrade --no-cache
# L'image tourne avec l'utilisateur nginx (UID 101) et écoute sur 8080 : aucun port privilégié.
USER 101
COPY nginx/default.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /app/dist/minibank-web/browser /usr/share/nginx/html
ENV MINIBANK_API_URL=http://gateway:8080
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s CMD wget -q -O /dev/null http://127.0.0.1:8080/healthz || exit 1
