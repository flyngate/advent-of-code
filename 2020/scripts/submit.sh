#/bin/bash

# submit the answer for the problem specified in .env

if [ -z "$1" ]; then
  echo "usage: submit.sh ANSWER"
  exit
fi

if [ ! -f ".env" ]; then
    echo "can't find .env file"
    exit
fi

set -a            
source .env
set +a

ANSWER="$1"
URL="https://adventofcode.com/$TARGET_YEAR/day/$TARGET_DAY/answer"

response=$(curl -X POST "$URL" \
  -H "Content-Type: application/x-www-form-urlencoded"  \
  -b "session=$ADVENT_OF_CODE_SESSION" \
  -d "level=$TARGET_LEVEL&answer=$ANSWER" \
  -s)

if [[ "$response" == *"one gold star"* ]]; then
  printf "That's the right answer! You receive \033[0;33mone gold star\033[0m.\n"
else
  echo "Error"
  echo "$response"
  # <main>
  # <article><p>That's not the right answer; your answer is too high.  If you're stuck, make sure you're using the full input data; there are also some general tips on the <a href="/2020/about">about page</a>, or you can ask for hints on the <a href="https://www.reddit.com/r/adventofcode/" target="_blank">subreddit</a>.  Please wait one minute before trying again. <a href="/2020/day/13">[Return to Day 13]</a></p></article>
  # </main>
fi