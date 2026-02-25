# Экзаменационное задание: Система управления заказами интернет-магазина

## 🎯 Цель проекта

Разработать консольное приложение на C# (.NET 8+) с использованием ADO.NET (Npgsql) для работы с базой данных PostgreSQL. Приложение должно обеспечивать выполнение CRUD‑операций и демонстрировать работу с параметризованными запросами обработкой результатов запросов (DataReader, DataSet) и другими возможностями ADO.NET.

---

## 📂 Структура базы данных

База данных должна содержать три таблицы. Каждая таблица должна иметь не менее 7 столбцов, а для каждой необходимо предоставить 10 SQL‑инсертов.

### 1. Таблица `products` – Товары

| Поле             | Тип данных                | Описание                                         |
| ---------------- | ------------------------- | ------------------------------------------------ |
| `id`             | SERIAL PRIMARY KEY        | Уникальный идентификатор товара                  |
| `name`           | VARCHAR(150) NOT NULL     | Наименование товара                              |
| `description`    | TEXT                      | Описание товара                                  |
| `price`          | DECIMAL(10,2) NOT NULL    | Цена товара                                      |
| `category`       | VARCHAR(50)               | Категория товара                                 |
| `stock_quantity` | INTEGER                   | Количество товара на складе                      |
| `manufacturer`   | VARCHAR(100)              | Производитель                                    |

Пример SQL‑инсертов (10 строк):

```sql
INSERT INTO products (name, description, price, category, stock_quantity, manufacturer) VALUES
('Product 1', 'Description for product 1', 19.99, 'Category A', 100, 'Manufacturer X'),
('Product 2', 'Description for product 2', 29.99, 'Category B', 150, 'Manufacturer Y'),
('Product 3', 'Description for product 3', 39.99, 'Category A', 200, 'Manufacturer Z'),
('Product 4', 'Description for product 4', 24.99, 'Category C', 120, 'Manufacturer X'),
('Product 5', 'Description for product 5', 49.99, 'Category B', 80, 'Manufacturer Y'),
('Product 6', 'Description for product 6', 59.99, 'Category C', 60, 'Manufacturer Z'),
('Product 7', 'Description for product 7', 15.99, 'Category A', 250, 'Manufacturer X'),
('Product 8', 'Description for product 8', 34.99, 'Category B', 90, 'Manufacturer Y'),
('Product 9', 'Description for product 9', 44.99, 'Category C', 110, 'Manufacturer Z'),
('Product 10', 'Description for product 10', 27.99, 'Category A', 130, 'Manufacturer X');
```

---

### 2. Таблица `customers` – Клиенты

| Поле               | Тип данных                | Описание                                         |
| ------------------ | ------------------------- | ------------------------------------------------ |
| `id`               | SERIAL PRIMARY KEY        | Уникальный идентификатор клиента                 |
| `first_name`       | VARCHAR(100) NOT NULL     | Имя клиента                                      |
| `last_name`        | VARCHAR(100) NOT NULL     | Фамилия клиента                                  |
| `email`            | VARCHAR(150) NOT NULL     | Электронная почта                                |
| `phone`            | VARCHAR(30)               | Номер телефона                                   |
| `address`          | VARCHAR(200)              | Адрес клиента                                    |
| `registration_date`| DATE                      | Дата регистрации клиента                         |

Пример SQL‑инсертов (10 строк):

```sql
INSERT INTO customers (first_name, last_name, email, phone, address, registration_date) VALUES
('Ivan', 'Ivanov', 'ivanov@example.com', '+71234567890', 'Address 1', '2024-01-10'),
('Maria', 'Petrova', 'petrova@example.com', '+71234567891', 'Address 2', '2024-02-05'),
('Alexey', 'Sidorov', 'sidorov@example.com', '+71234567892', 'Address 3', '2024-03-12'),
('Elena', 'Smirnova', 'smirnova@example.com', '+71234567893', 'Address 4', '2024-04-18'),
('Sergey', 'Kuznetsov', 'kuznetsov@example.com', '+71234567894', 'Address 5', '2024-05-22'),
('Natalia', 'Volkova', 'volkova@example.com', '+71234567895', 'Address 6', '2024-06-30'),
('Dmitry', 'Orlov', 'orlov@example.com', '+71234567896', 'Address 7', '2024-07-15'),
('Olga', 'Morozova', 'morozova@example.com', '+71234567897', 'Address 8', '2024-08-20'),
('Pavel', 'Fedorov', 'fedorov@example.com', '+71234567898', 'Address 9', '2024-09-05'),
('Svetlana', 'Nikitina', 'nikitina@example.com', '+71234567899', 'Address 10', '2024-10-11');
```

---

### 3. Таблица `orders` – Заказы

| Поле           | Тип данных                | Описание                                                     |
| -------------- | ------------------------- | ------------------------------------------------------------ |
| `id`           | SERIAL PRIMARY KEY        | Уникальный идентификатор заказа                              |
| `customer_id`  | INTEGER NOT NULL          | Внешний ключ к таблице `customers`                           |
| `product_id`   | INTEGER NOT NULL          | Внешний ключ к таблице `products`                            |
| `order_date`   | TIMESTAMP NOT NULL        | Дата и время заказа                                          |
| `quantity`     | INTEGER                   | Количество заказанного товара                                |
| `total_price`  | DECIMAL(10,2)             | Общая стоимость заказа                                       |
| `status`       | VARCHAR(50)               | Статус заказа (например, 'новый', 'обработан', 'отменён')      |

Пример SQL‑инсертов (10 строк):

```sql
INSERT INTO orders (customer_id, product_id, order_date, quantity, total_price, status) VALUES
(1, 2, '2024-02-15 10:00:00', 2, 59.98, 'новый'),
(2, 5, '2024-03-16 11:30:00', 1, 49.99, 'обработан'),
(3, 1, '2024-04-20 09:45:00', 3, 59.97, 'новый'),
(4, 7, '2024-05-05 14:20:00', 2, 31.98, 'отменён'),
(5, 4, '2024-06-10 16:00:00', 1, 24.99, 'обработан'),
(6, 9, '2024-07-12 12:15:00', 2, 89.98, 'новый'),
(7, 3, '2024-08-18 13:50:00', 1, 39.99, 'обработан'),
(8, 8, '2024-09-22 15:05:00', 4, 139.96, 'новый'),
(9, 10, '2024-10-30 10:30:00', 2, 55.98, 'обработан'),
(10, 6, '2024-11-11 17:40:00', 1, 59.99, 'новый');
```

---

## 🔍 Дополнительные SQL запросы

1. **Выбор товаров по категории**  
   - **Сервис:** ProductService  
   - **Метод:** DataSet GetProductsByCategory(string category)  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести список товаров по заданной категории.

2. **Уникальные производители**  
   - **Сервис:** ProductService  
   - **Метод:** DataSet GetUniqueManufacturers()  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести список уникальных производителей из таблицы products.

3. **Регистрация клиентов**  
   - **Сервис:** CustomerService  
   - **Метод:** DataSet GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести список клиентов, зарегистрированных между двумя датами, отсортированных по дате регистрации.

4. **Группировка заказов**  
   - **Сервис:** OrderService  
   - **Метод:** DataSet GetOrderCountByCustomer()  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести количество заказов для каждого клиента.

5. **Клиент с максимальным числом заказов**  
   - **Сервис:** OrderService  
   - **Метод:** DataSet GetCustomerWithMaxOrders()  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести данные клиента с наибольшим числом заказов.

6. **Заказы с высокой стоимостью**  
   - **Сервис:** OrderService  
   - **Метод:** DataSet GetOrdersAboveAverageTotalPrice()  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести список заказов, у которых общая стоимость выше среднего по всем заказам.

7. **Заказы клиента**  
   - **Сервис:** OrderService  
   - **Метод:** DataSet GetOrdersByCustomer(int customerId)  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести список заказов для конкретного клиента с использованием JOIN таблиц.

8. **Сортировка заказов**  
   - **Сервис:** OrderService  
   - **Метод:** DataSet GetNewOrdersSortedByDate()  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести список заказов со статусом «новый», отсортированных по дате заказа.

9. **Суммарная стоимость заказов по клиенту**  
   - **Сервис:** OrderService  
   - **Метод:** DataSet GetTotalOrderValueByCustomer()  
   - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
   - **Описание:** Вывести список клиентов с суммарной стоимостью заказов, используя JOIN таблиц orders и customers и группировку по клиенту.

10. **Сводная статистика по товарам**  
    - **Сервис:** OrderService  
    - **Метод:** DataSet GetProductOrderStatistics()  
    - **Инструменты:** NpgsqlCommand, NpgsqlDataAdapter, DataSet  
    - **Описание:** Вывести список товаров с количеством заказов и суммарной выручкой для каждого товара, используя JOIN таблиц products и orders с группировкой по товару.

---