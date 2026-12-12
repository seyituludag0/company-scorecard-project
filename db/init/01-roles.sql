-- Local development only (compose.yaml). ADR 0002: migrations run as scorecard_owner,
-- the application connects as scorecard_app — not the table owner, no BYPASSRLS.
CREATE ROLE scorecard_owner LOGIN PASSWORD 'scorecard_owner_dev' NOSUPERUSER;
CREATE ROLE scorecard_app LOGIN PASSWORD 'scorecard_app_dev' NOSUPERUSER NOBYPASSRLS;
ALTER DATABASE scorecard OWNER TO scorecard_owner;
