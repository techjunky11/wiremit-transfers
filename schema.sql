-- Clean slate for local re-runs (safe on fresh Docker init too)
DROP TABLE IF EXISTS transfers CASCADE;
DROP TABLE IF EXISTS recipients CASCADE;
DROP TABLE IF EXISTS customers CASCADE;

-- 1. Customers table
CREATE TABLE customers (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(255) NOT NULL UNIQUE,
    phone_number VARCHAR(30) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 2. Recipients table (each belongs to one customer)
CREATE TABLE recipients (
    id SERIAL PRIMARY KEY,
    customer_id INT NOT NULL REFERENCES customers(id) ON DELETE RESTRICT,
    full_name VARCHAR(150) NOT NULL,
    account_number VARCHAR(100) NOT NULL,
    country_code CHAR(2) NOT NULL DEFAULT 'ZW',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 3. Transfers table
CREATE TABLE transfers (
    id SERIAL PRIMARY KEY,
    customer_id INT NOT NULL REFERENCES customers(id) ON DELETE RESTRICT,
    recipient_id INT NOT NULL REFERENCES recipients(id) ON DELETE RESTRICT,
    amount NUMERIC(12, 2) NOT NULL CHECK (amount >= 10.00 AND amount <= 1000.00),
    fee NUMERIC(12, 2) NOT NULL CHECK (fee >= 2.00),
    total NUMERIC(12, 2) NOT NULL CHECK (total = amount + fee),
    status VARCHAR(20) NOT NULL DEFAULT 'PENDING'
        CHECK (status IN ('PENDING', 'PAID', 'FAILED', 'CANCELLED')),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Helpful indexes for Task 1 queries and Task 3 API endpoints
CREATE INDEX idx_recipients_customer_id ON recipients(customer_id);
CREATE INDEX idx_transfers_customer_id_created_at ON transfers(customer_id, created_at DESC);
CREATE INDEX idx_transfers_status_created_at ON transfers(status, created_at);

-- ============================================================================
-- SAMPLE DATA (4 customers, 5 recipients, 12 transfers)
-- ============================================================================

-- Customers (Customer 4 will have zero transfers to test Query C)
INSERT INTO customers (id, full_name, email, phone_number, created_at) VALUES
    (1, 'Tendai Moyo', 'tendai.moyo@example.co.zw', '+263771234567', NOW() - INTERVAL '60 days'),
    (2, 'Rumbidzai Chikwanda', 'rumbi.chikwanda@example.co.zw', '+263772345678', NOW() - INTERVAL '45 days'),
    (3, 'Farai Ndlovu', 'farai.ndlovu@example.co.zw', '+263773456789', NOW() - INTERVAL '30 days'),
    (4, 'Chipo Mutasa', 'chipo.mutasa@example.co.zw', '+263774567890', NOW() - INTERVAL '5 days');

-- Recipients (each owned by a specific customer)
INSERT INTO recipients (id, customer_id, full_name, account_number, country_code, created_at) VALUES
    (1, 1, 'Tariro Moyo', 'ZW-ECO-0779001122', 'ZW', NOW() - INTERVAL '55 days'),
    (2, 1, 'Blessing Gumbo', 'ZW-CBZ-0011223344', 'ZW', NOW() - INTERVAL '40 days'),
    (3, 2, 'Nyasha Chikwanda', 'ZW-INN-0788112233', 'ZW', NOW() - INTERVAL '40 days'),
    (4, 3, 'Kudzai Ndlovu', 'ZW-FBC-5566778899', 'ZW', NOW() - INTERVAL '25 days'),
    (5, 3, 'Tinashe Sibanda', 'ZW-ECO-0775443322', 'ZW', NOW() - INTERVAL '20 days');

-- Transfers
-- Mix of PENDING (>1h old & <1h old), PAID, FAILED, CANCELLED
-- Mix of current month (date_trunc('month', NOW()) + ...) and previous month (- INTERVAL '35 days')
-- Fee rule: MAX(2.00, ROUND(amount * 0.03, 2)), total = amount + fee
INSERT INTO transfers (id, customer_id, recipient_id, amount, fee, total, status, created_at) VALUES
    -- Customer 1 (Tendai Moyo)
    (1,  1, 1, 500.00, 15.00, 515.00, 'PAID',      NOW() - INTERVAL '35 days'),
    (2,  1, 1, 200.00,  6.00, 206.00, 'PAID',      date_trunc('month', NOW()) + INTERVAL '1 day 09 hours'),
    (3,  1, 2,  50.00,  2.00,  52.00, 'PENDING',   NOW() - INTERVAL '3 hours'), -- > 1 hour old (Query A)
    (4,  1, 2,  25.00,  2.00,  27.00, 'CANCELLED', date_trunc('month', NOW()) + INTERVAL '2 days 14 hours'),

    -- Customer 2 (Rumbidzai Chikwanda)
    (5,  2, 3, 800.00, 24.00, 824.00, 'PAID',      date_trunc('month', NOW()) + INTERVAL '1 day 11 hours'),
    (6,  2, 3, 150.00,  4.50, 154.50, 'PENDING',   NOW() - INTERVAL '90 minutes'), -- > 1 hour old (Query A)
    (7,  2, 3,  10.00,  2.00,  12.00, 'FAILED',    NOW() - INTERVAL '40 days'),
    (8,  2, 3, 100.00,  3.00, 103.00, 'PENDING',   NOW() - INTERVAL '15 minutes'), -- < 1 hour old (excluded from Query A)

    -- Customer 3 (Farai Ndlovu)
    (9,  3, 4, 300.00,  9.00, 309.00, 'PAID',      date_trunc('month', NOW()) + INTERVAL '2 days 08 hours'),
    (10, 3, 5,  66.67,  2.00,  68.67, 'PAID',      date_trunc('month', NOW()) + INTERVAL '3 days 16 hours'),
    (11, 3, 4, 400.00, 12.00, 412.00, 'PENDING',   NOW() - INTERVAL '5 hours'), -- > 1 hour old (Query A)
    (12, 3, 5, 1000.00, 30.00, 1030.00, 'FAILED',  NOW() - INTERVAL '32 days');

-- Reset SERIAL sequences so future API inserts don't collide with seeded IDs
SELECT setval(pg_get_serial_sequence('customers', 'id'), (SELECT MAX(id) FROM customers));
SELECT setval(pg_get_serial_sequence('recipients', 'id'), (SELECT MAX(id) FROM recipients));
SELECT setval(pg_get_serial_sequence('transfers', 'id'), (SELECT MAX(id) FROM transfers));