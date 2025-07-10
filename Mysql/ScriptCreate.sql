CREATE SCHEMA IF NOT EXISTS mybudget;
USE mybudget;

DROP TABLE expenses;

-- Criação da tabela de despesas
CREATE TABLE IF NOT EXISTS expenses (
    id CHAR(36) PRIMARY KEY,
    date DATE NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    description VARCHAR(255) NOT NULL,
    payment_status TINYINT NOT NULL DEFAULT 0,
	sub_category_id CHAR(36) NOT NULL,
    observation TEXT,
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

