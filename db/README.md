# Database


## How the tables fit together

```mermaid
erDiagram
    books ||--o{ book_authors : "written by"
    authors ||--o{ book_authors : "wrote"
    books ||--o{ reads : "read as"
```

## Tables

### `books`


| Column | Required | Notes |
|---|---|---|
| `id` | Yes | Primary key |
| `title` | Yes | Can't be blank |
| `isbn` | No | |
| `cover_url` | No | |
| `page_count` | No | Above zero |
| `created_at` | Yes | |
| `updated_at` | Yes | |

### `authors`

| Column | Required | Notes |
|---|---|---|
| `id` | Yes | Primary key |
| `name` | Yes | Unique |

### `book_authors`

| Column | Required | Notes |
|---|---|---|
| `book_id` | Yes | |
| `author_id` | Yes | |

### `reads`

| Column | Required | Notes |
|---|---|---|
| `id` | Yes | Primary key |
| `book_id` | Yes | |
| `started_on` | No | Optional, as I may not remember |
| `ended_on` | No | Empty while in progress. |
| `outcome` | Yes | `in_progress`, `finished` or `abandoned` |
| `created_at` | Yes | |


