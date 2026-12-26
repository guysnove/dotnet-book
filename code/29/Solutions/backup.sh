#!/usr/bin/env bash
# Independent exercise B (Chapter 29): a safe, timestamped SQLite backup that keeps the newest 7.
# Usage: ./backup.sh /srv/taskflow/data/taskflow.db /srv/taskflow/backups
set -euo pipefail
db="$1"; dir="$2"
mkdir -p "$dir"
file="$dir/taskflow-$(date +%Y%m%d-%H%M%S).db"
sqlite3 "$db" ".backup '$file'"                       # safe even while TaskFlow is running
check=$(sqlite3 "$file" "PRAGMA integrity_check;")
if [ "$check" != "ok" ]; then echo "Backup is damaged: $check" >&2; exit 1; fi
echo "Backed up to $file"
ls -1t "$dir"/taskflow-*.db | tail -n +8 | xargs -r rm --   # delete all but the newest 7
echo "Backups kept: $(ls -1 "$dir"/taskflow-*.db | wc -l)"
