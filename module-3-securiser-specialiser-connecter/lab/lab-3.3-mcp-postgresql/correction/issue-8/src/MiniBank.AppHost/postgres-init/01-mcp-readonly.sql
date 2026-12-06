-- Exécuté par psql à la première initialisation du conteneur PostgreSQL.
-- Rôle de l'agent : il se connecte, il lit, et rien d'autre.
\getenv mdp MCP_READONLY_PASSWORD
CREATE ROLE mcp_readonly LOGIN PASSWORD :'mdp';

-- Les bases créées ensuite (accountsdb) sont copiées de template1 : elles héritent de ce droit par défaut,
-- qui donne SELECT sur chaque table que postgres créera, migrations comprises.
\connect template1
ALTER DEFAULT PRIVILEGES FOR ROLE postgres IN SCHEMA public GRANT SELECT ON TABLES TO mcp_readonly;
