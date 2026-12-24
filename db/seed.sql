insert into books (title, page_count) values
    ('Dune', 600),
    ('Project Hail Mary', 480),
    ('Good Omens', 400),
    ('The Hobbit', 310),
    ('Ulysses', 730),
    ('Mort', null);

insert into authors (name) values
    ('Frank Herbert'),
    ('Andy Weir'),
    ('Terry Pratchett'),
    ('Neil Gaiman'),
    ('J.R.R. Tolkien'),
    ('James Joyce');

insert into book_authors (book_id, author_id) values
    (1, 1),
    (2, 2),
    (3, 3),
    (3, 4),
    (4, 5),
    (5, 6),
    (6, 3);

insert into reads (book_id, started_on, ended_on, outcome) values
    (2, '2026-12-01', null,         'in_progress'),
    (3, '2026-03-02', '2026-03-20', 'finished'),
    (4, '2025-06-01', '2025-06-14', 'finished'),
    (4, '2026-07-05', '2026-07-16', 'finished'),
    (5, null,         null,         'abandoned'),
    (6, null,         '2026-01-10', 'finished'),
    (6, '2026-12-15', null,         'in_progress');
