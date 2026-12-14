"""Проверка сценариев ЛР03 на схеме из ЛР01. База хранится в памяти."""
from pathlib import Path
import sqlite3

source = Path(__file__).resolve().parents[1] / 'Lab01' / 'Library.DAL'
db = sqlite3.connect(':memory:')
for script in ('Schema.sql', 'Seed.sql'):
    db.executescript((source / script).read_text(encoding='utf-8-sig'))


def expect_conflict(sql, field):
    try:
        db.execute(sql)
    except sqlite3.IntegrityError as exc:
        if str(exc) != 'UNIQUE constraint failed: ' + field:
            raise
        print('Повторная запись отклонена по полю', field)
    else:
        raise AssertionError('Ожидался конфликт в поле ' + field)


def check(sql, expected):
    value = db.execute(sql).fetchone()[0]
    if value != expected:
        raise AssertionError(f'{sql}: {value} != {expected}')


check("SELECT count(*) FROM sqlite_schema WHERE type='table'", 12)
check("SELECT count(*) FROM sqlite_schema s, pragma_foreign_key_list(s.name) WHERE s.type='table'", 13)
check("SELECT count(*) FROM pragma_foreign_key_check", 0)

available = """SELECT count(*) FROM Copies c WHERE c.BookId=1
    AND NOT EXISTS (SELECT 1 FROM Loans l WHERE l.CopyId=c.Id AND l.ReturnedOn IS NULL)"""
check(available, 2)
db.execute("INSERT INTO Loans VALUES (1,1,1,1,'2026-11-01','2026-11-15',NULL)")
check(available, 1)
expect_conflict("INSERT INTO Loans VALUES (2,1,2,1,'2026-11-02','2026-11-16',NULL)", 'Loans.CopyId')
db.execute("INSERT INTO Loans VALUES (2,2,2,1,'2026-11-02','2026-11-16',NULL)")
check(available, 0)
print('Обе книги выданы. Свободных экземпляров нет.')

# Для третьего читателя оформляется бронь на издание.
db.execute("INSERT INTO Readers VALUES (3,'Читатель 3','R-03')")
db.execute("INSERT INTO Reservations VALUES (1,1,3,'2026-11-03','waiting')")
check("SELECT count(*) FROM Reservations WHERE BookId=1 AND ReaderId=3 AND Status='waiting'", 1)
print('Бронь сохранена по изданию и читателю.')

db.execute("UPDATE Loans SET ReturnedOn='2026-11-17' WHERE Id=1")
check("SELECT julianday(ReturnedOn)-julianday(DueOn) FROM Loans WHERE Id=1", 2)
check(available, 1)
# Сумма условная. Здесь проверяется уникальность штрафа, а не тариф.
db.execute("INSERT INTO Fines VALUES (1,1,10,0)")
expect_conflict("INSERT INTO Fines VALUES (2,1,10,0)", 'Fines.LoanId')
db.execute("INSERT INTO Loans VALUES (3,1,3,1,'2026-11-17','2026-12-01',NULL)")
db.execute("UPDATE Reservations SET Status='done' WHERE Id=1")
check("SELECT count(*) FROM Loans WHERE CopyId=1", 2)
check(available, 0)
check("SELECT count(*) FROM pragma_foreign_key_check", 0)
print('После возврата экземпляр выдан другому читателю. История сохранена.')
db.close()
