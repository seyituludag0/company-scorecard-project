-- Local development only (compose.yaml). ADR 0002: migrations run as scorecard_owner,
-- the application connects as scorecard_app — not the table owner, no BYPASSRLS.
-- ADR 0004: sign-in and sign-up use scorecard_identity — the only role that reaches the identity schema.
CREATE ROLE scorecard_owner LOGIN PASSWORD 'scorecard_owner_dev' NOSUPERUSER;
CREATE ROLE scorecard_app LOGIN PASSWORD 'scorecard_app_dev' NOSUPERUSER NOBYPASSRLS;
CREATE ROLE scorecard_identity LOGIN PASSWORD 'scorecard_identity_dev' NOSUPERUSER NOBYPASSRLS;
ALTER DATABASE scorecard OWNER TO scorecard_owner;
