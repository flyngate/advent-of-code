#/bin/bash

# fetch the full input of the problem specified in .env

if [ ! -f ".env" ]; then
    echo "can't find .env file"
    exit
fi

set -a            
source .env
set +a

URL="https://adventofcode.com/$TARGET_YEAR/day/$TARGET_DAY/input"
OUTPUT="input.txt"

curl -b "session=$ADVENT_OF_CODE_SESSION" --output "$OUTPUT" "$URL"