CREATE SCHEMA IF NOT EXISTS mybudget;
USE mybudget;

-- 1. Usuários
CREATE TABLE IF NOT EXISTS users (
    id BINARY(16) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    email VARCHAR(255) UNIQUE NOT NULL,
    phone VARCHAR(20) NULL,
    birth_date DATE NULL,
    gender VARCHAR(20) NULL,
    avatar_url VARCHAR(500) NULL,
    password_hash VARCHAR(255) NOT NULL,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- 2. Categorias
CREATE TABLE IF NOT EXISTS categories (
    id BINARY(16) PRIMARY KEY,
    user_id BINARY(16) NOT NULL,
    name VARCHAR(100) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_categories_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    UNIQUE KEY idx_user_category_name (user_id, name)
);

-- 3. Sub-categorias
CREATE TABLE IF NOT EXISTS sub_categories (
    id BINARY(16) PRIMARY KEY,
    user_id BINARY(16) NOT NULL,
    category_id BINARY(16) NOT NULL,
    name VARCHAR(100) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_sub_categories_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT fk_sub_categories_cat FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE CASCADE,
    UNIQUE KEY idx_user_subcategory_name (category_id, name)
);

-- 4. Contas Fixas / Recorrentes (Regra Pai)
CREATE TABLE IF NOT EXISTS recurring_expenses (
    id BINARY(16) PRIMARY KEY,
    user_id BINARY(16) NOT NULL,
    sub_category_id BINARY(16) NOT NULL,
    title VARCHAR(255) NOT NULL,
    amount_type TINYINT NOT NULL, -- 0 = FIXED (Fixo), 1 = VARIABLE (Variável)
    base_amount DECIMAL(10,2) NOT NULL CHECK (base_amount >= 0),
    due_day INT NOT NULL CHECK (due_day BETWEEN 1 AND 31),
	observation VARCHAR(500) NULL,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_recurring_expenses_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT fk_recurring_expenses_subcat FOREIGN KEY (sub_category_id) REFERENCES sub_categories(id) ON DELETE RESTRICT
);

CREATE INDEX idx_recurring_expenses_user ON recurring_expenses (user_id, is_active);

-- 5. Despesas (Lançamentos do Mês)
CREATE TABLE IF NOT EXISTS expenses (
    id BINARY(16) PRIMARY KEY,
    user_id BINARY(16) NOT NULL,
    recurring_expense_id BINARY(16) NULL, -- FK opcional para vincular à conta fixa
    sub_category_id BINARY(16) NOT NULL,
    transaction_date DATETIME NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    description VARCHAR(255) NOT NULL,
    payment_status TINYINT NOT NULL DEFAULT 0,
    payment_method TINYINT NOT NULL DEFAULT 1, -- 1 = Pix, 2 = CreditCard, 3 = DebitCard, 4 = Cash, etc.
    observation TEXT,
    due_date DATE NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_expenses_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT fk_expenses_recurring FOREIGN KEY (recurring_expense_id) REFERENCES recurring_expenses(id) ON DELETE SET NULL,
    CONSTRAINT fk_expenses_subcat FOREIGN KEY (sub_category_id) REFERENCES sub_categories(id) ON DELETE RESTRICT
);

CREATE INDEX idx_expenses_user_date ON expenses (user_id, transaction_date);
CREATE INDEX idx_expenses_user_subcat ON expenses (user_id, sub_category_id);
CREATE INDEX idx_expenses_recurring ON expenses (recurring_expense_id);
CREATE INDEX idx_expenses_payment_method ON expenses (user_id, payment_method);

-- 6. Receitas
CREATE TABLE IF NOT EXISTS incomes (
    id BINARY(16) PRIMARY KEY,
    user_id BINARY(16) NOT NULL,
    description VARCHAR(255) NOT NULL,
    transaction_date DATETIME NOT NULL,
    amount DECIMAL(10,2) NOT NULL CHECK (amount > 0),
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_incomes_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

CREATE INDEX idx_incomes_user_date ON incomes (user_id, transaction_date);

-- 7. Fluxo de Caixa
CREATE TABLE IF NOT EXISTS cash_flow (
    id BINARY(16) PRIMARY KEY,
    user_id BINARY(16) NOT NULL,
    reference_id BINARY(16) NOT NULL,
    flow_type TINYINT NOT NULL,
    transaction_date DATETIME NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    balance_after DECIMAL(18,2) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_cash_flow_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

CREATE INDEX idx_cash_flow_user_timeline ON cash_flow (user_id, transaction_date, created_at, id);
CREATE INDEX idx_cash_flow_reference ON cash_flow (reference_id);
CREATE INDEX idx_cash_flow_user ON cash_flow (user_id);