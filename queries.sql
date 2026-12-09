-- ============================================================================
-- Query (a): List PENDING transfers older than 1 hour, with customer & recipient names
-- ============================================================================
SELECT
    t.id AS transfer_id,
    c.full_name AS customer_name,
    r.full_name AS recipient_name,
    t.amount,
    t.fee,
    t.total,
    t.status,
    t.created_at
FROM transfers t
JOIN customers c ON c.id = t.customer_id
JOIN recipients r ON r.id = t.recipient_id
WHERE t.status = 'PENDING'
  AND t.created_at < NOW() - INTERVAL '1 hour'
ORDER BY t.created_at ASC;


-- ============================================================================
-- Query (b): Total amount and total fees per customer for this month, highest first
-- ============================================================================
SELECT
    c.id AS customer_id,
    c.full_name AS customer_name,
    COUNT(t.id) AS transfer_count,
    SUM(t.amount) AS total_amount,
    SUM(t.fee) AS total_fees
FROM transfers t
JOIN customers c ON c.id = t.customer_id
WHERE t.created_at >= date_trunc('month', NOW())
  AND t.created_at < date_trunc('month', NOW()) + INTERVAL '1 month'
GROUP BY c.id, c.full_name
ORDER BY total_amount DESC;


-- ============================================================================
-- Query (c): List customers who have never sent a transfer
-- ============================================================================
SELECT
    c.id AS customer_id,
    c.full_name,
    c.email,
    c.phone_number,
    c.created_at
FROM customers c
LEFT JOIN transfers t ON t.customer_id = c.id
WHERE t.id IS NULL
ORDER BY c.id ASC;