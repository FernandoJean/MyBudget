CREATE SCHEMA IF NOT EXISTS mybudget;
USE mybudget;

DROP TABLE expenses;

-- Criação da tabela de despesas
CREATE TABLE IF NOT EXISTS expenses (
    id CHAR(36) PRIMARY KEY,
    date DATETIME NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    description VARCHAR(255) NOT NULL,
    payment_status TINYINT NOT NULL DEFAULT 0,
	sub_category_id CHAR(36) NOT NULL,
    observation TEXT,
    due_date DATE NULL,
    FOREIGN KEY (sub_category_id) REFERENCES sub_categories(id) ON DELETE RESTRICT
);

-- Criação da tabela de categoria de despesas
CREATE TABLE categories (
    id CHAR(36) PRIMARY KEY,
    name VARCHAR(100) UNIQUE NOT NULL
);

-- Criação da tabela de sub-categoria de despesas
CREATE TABLE sub_categories (
    id CHAR(36) PRIMARY KEY,
    name VARCHAR(100) UNIQUE NOT NULL,
    category_id CHAR(36) NOT NULL,
    FOREIGN KEY (category_id) REFERENCES Categories(Id) ON DELETE RESTRICT
);

-- Criação da tabela de receita
CREATE TABLE IF NOT EXISTS incomes (
    id CHAR(36) PRIMARY KEY,
    description VARCHAR(255) NOT NULL,
    date DATE NOT NULL,
    amount DECIMAL(10,2) NOT NULL CHECK (amount > 0)
);

-- Criação da tabela de fluxo de caixa
CREATE TABLE cash_flow (
  id CHAR(36) NOT NULL,
  reference_id CHAR(36) NOT NULL, -- id da income ou expense
  flow_type TINYINT NOT NULL, -- 0 = INCOME, 1 = EXPENSE
  date DATETIME NOT NULL, -- data financeira (informada pelo usuário)
  created_at DATETIME DEFAULT CURRENT_TIMESTAMP, -- data real de criação no sistema
  amount DECIMAL(10,2) NOT NULL,
  balance_after DECIMAL(10,2) NOT NULL, -- saldo acumulado após essa operação
  PRIMARY KEY (id)
);

