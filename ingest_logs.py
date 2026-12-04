"""Minimal CSV-to-SQL staging loader for daily substation inspection exports."""
import csv
import pyodbc

CONN_STR = "Driver={ODBC Driver 18 for SQL Server};Server=localhost;Database=GridOps;Trusted_Connection=yes;"

def load_csv_to_sql(csv_path: str) -> None:
    with pyodbc.connect(CONN_STR) as conn, open(csv_path, newline="", encoding="utf-8") as f:
        cursor = conn.cursor()
        for row in csv.DictReader(f):
            cursor.execute(
                "INSERT INTO InspectionLogs (SubstationCode, FeederId, RawNotes) VALUES (?, ?, ?)",
                row["substation_code"], row["feeder_id"], row["raw_notes"]
            )
        conn.commit()

if __name__ == "__main__":
    load_csv_to_sql("sample_inspection_logs.csv")
