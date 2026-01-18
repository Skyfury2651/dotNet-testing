#!/bin/bash

# Wait for SQL Server to be ready
echo "Waiting for SQL Server to start..."
export STATUS=1
i=0

while [[ $STATUS -ne 0 ]] && [[ $i -lt 30 ]]; do
	i=$i+1
	/opt/mssql-tools18/bin/sqlcmd -t 1 -U sa -P $MSSQL_SA_PASSWORD -Q "select 1" -C >> /dev/null
	STATUS=$?
	sleep 1
done

if [ $STATUS -ne 0 ]; then
	echo "Error: SQL Server took too long to start."
	exit 1
fi

echo "SQL Server is up - creating database $DB_NAME..."


# Create the specific database for this container
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P $MSSQL_SA_PASSWORD -Q "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'$DB_NAME') CREATE DATABASE [$DB_NAME]" -C

# Run Schema Script if exists
if [ -f /usr/src/app/db-schema.sql ]; then
    echo "Running schema script..."
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P $MSSQL_SA_PASSWORD -d $DB_NAME -i /usr/src/app/db-schema.sql -C
fi

echo "Database creation finished."
