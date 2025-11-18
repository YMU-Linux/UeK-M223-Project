# Use the official PostgreSQL Alpine image
FROM postgres:17-alpine

# Set environment variables for database, user, and password
ENV POSTGRES_DB=Dinner
ENV POSTGRES_USER=Dinner
ENV POSTGRES_PASSWORD=Dinner

# Optional: copy SQL initialization scripts (if you have any)
# COPY ./init.sql /docker-entrypoint-initdb.d/

# Expose the PostgreSQL port
EXPOSE 5432

# By default, the postgres image CMD is used, no need to redefine it
# CMD ["postgres"]

