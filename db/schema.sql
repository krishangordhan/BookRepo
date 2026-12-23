drop table if exists reads, book_authors, authors, books;

create table books (
    id         bigint generated always as identity primary key,
    title      text not null check (trim(title) <> ''),
    isbn       text,
    cover_url  text,
    page_count int check (page_count > 0),
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now()
);

create table authors (
    id   bigint generated always as identity primary key,
    name text not null unique
);

create table book_authors (
    book_id   bigint not null references books on delete cascade,
    author_id bigint not null references authors,
    primary key (book_id, author_id)
);

create table reads (
    id         bigint generated always as identity primary key,
    book_id    bigint not null references books on delete cascade,
    started_on date,
    ended_on   date,
    outcome    text not null check (outcome in ('in_progress', 'finished', 'abandoned')),
    created_at timestamptz not null default now(),
    check (ended_on >= started_on),
    check (outcome <> 'in_progress' or ended_on is null)
);

create unique index on reads (book_id) where outcome = 'in_progress';
