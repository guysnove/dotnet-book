---
chapter: 25
lesson: 1
---

# Passwords and hashing

## Two questions {: data-t="154" }

### Authentication and authorization

{{picture 25-003-0 | Authentication and authorization. Authentication Authorization Who are you? What may you do? @ proving an identity e checking permission @ email + password, then a cookie @ signed in? an admin? your task? e fails > 'please sign in' @ fails > 'not allowed' (or 'not found’) e@ in ASP.NET Core: UseAuthentication @ in ASP.NET Core: UseAuthorization, [Authorize] A hotel: the it desk checks your passport (authentication); …}}

Two questions, which people often mix up, because the words look alike. Authentication: who are you? It’s about proving an identity. On a website, usually with an email address and a password, after which the site remembers you with a cookie. When it fails, the answer is: please sign in. Authorization: what may you do? It’s about permission. Are you signed in at all? Are you an administrator? Is this task yours? When it fails, the answer is: you’re not allowed. Or, as you’ll see, sometimes: there’s nothing here. Think of a hotel. At the front desk, they check your passport: that’s authentication.

Then they give you a key card, which opens your room, and not the others: that’s authorization. You need both, and they’re separate steps.

### The answers you’ll see in this chapter

{{picture 25-004-0 | The answers you’ll see in this chapter. Situation TaskFlow answers Meaning 302 > authenticate first Not signed in, opens /tasks /account/signin?ReturnUrl=/tasks Signed in, opens an admin page, 302 > /account/denied not allowed isn't admin Signed in, opens someone else's 404 Not Found nothing for you here task A POST without the anti-forgery token 400 Bad Request not a real form of ours}}

Here are the answers you’ll see in this chapter, side by side, so you can recognise each one. Not signed in, and asking for a private page: a redirect to the sign-in page, remembering where you wanted to go. Signed in, but not allowed, like a normal user on an admin page: a redirect to the access denied page. Signed in, but asking for someone else’s data: not found. And a form posted without the anti-forgery token: bad request, as in the last chapter. Four different situations, four different answers, and each one tells you which check stopped the request.

### The two questions: what to remember

{{picture 25-005-0 | The two questions: what to remember. Authentication: who are you? (sign in) Authorization: what may you do? (policies, roles, owners) The cookie carries claims on every request 302 to sign in, 302 to denied, 404 for others' data}}

The basics, in four lines, before we start. Authentication asks who you are, and ends with a cookie. Authorization asks what you may do: by policy, by role, or by owner. The cookie carries claims about you on every request. And each kind of refusal has its own answer.

### Ways to prove who you are

{{picture 25-006-0 | Ways to prove who you are. Method How it works Seen in Password something you know TaskFlow, most sites Email link a one-time link proves you own the address ‘magic link' sign-ins Another account Google or Microsoft vouches for you 'Sign in with...’ buttons a code from your phone, as well as the A second factor banks, email password a key kept by your device, unlocked by Passkeys fingerprint or PIN newer sites and ph…}}

Passwords are only one way to prove who you are. A quick tour, so you recognise the others. A password: something you know. That’s what we’ll build. An email link: the site sends a one-time link, and clicking it proves you own the address. Another account: a big provider, like Google or Microsoft, vouches for you, and the site receives claims about you. A second factor: a code from your phone, as well as the password, so a stolen password isn’t enough.

And passkeys: a secret key stored by your device, unlocked with your fingerprint or a PIN, with no password at all. Whatever the method, the result is the same: the site ends up with claims about you, in a cookie. So everything after sign-in in this chapter applies to all of them.

### HTTP forgets: how a site remembers you

{{picture 25-007-0 | HTTP forgets: how a site remembers you. POST /account/signin The server checks them Set-Cookie: TaskFlow.Signin=... email + password against the stored hash encrypted: user id, name, role Your code UseAuthentication Every later request knows who it is decrypts it > HttpContext.User the browser sends the cookie back}}

There’s a basic problem to solve first. As you learned in Chapter 16, HTTP forgets: every request stands alone. So how does a site remember that you signed in a minute ago? With a cookie. Here’s the whole journey. You send your email and password, once, with a POST. The server checks them, against what it stored when you registered. If they’re right, the response includes a Set Cookie header. The cookie holds a few facts about you, like your user id and name, encrypted so that nobody can read or change them. From then on, the browser sends that cookie back automatically, with every request to the site. On each request, ASP.NET Core’s authentication middleware decrypts it, and turns it into `HttpContext.User`: the signed-in person.

And your code can ask who it is. Your password travelled once. After that, the cookie is your proof of identity, which is why it must be protected, as you’ll see.

### claims: the facts in TaskFlow’s cookie

{{picture 25-008-0 | claims: the facts in TaskFlow’s cookie. claim type Value for Ana Used for NameIdentifier her id: every query's owner Name Ana the menu: User.Identity.Name Email ana@example.com showing her address Role Admin (first user only) [Authorize(Roles = 'Admin')]}}

The facts inside the cookie are called claims. Here are the four TaskFlow uses. Each claim is a type and a value, like a line on an identity card. Name Identifier: the user’s id. Every query for tasks uses it. Name: the display name, which the menu shows. Email: her address. And Role: Admin, but only for the first user. The authorization system reads it for admin pages. Together, the claims make up `HttpContext.User`. They’re decided by the server at sign-in, encrypted, and can’t be changed by the browser.

### The plan for this chapter

{{picture 25-009-0 | The plan for this chapter. 1. Passwords 2. Users in TaskFlow 3. Signing in why hashing, and how a table, a migration, registration cookies, claims, secure by default 6. Limits, and Identity 5. Case study 4. Whose data? what cookies can't do one line missing each user's own tasks; roles}}

Here’s the plan. First, passwords: why we never store them, and what we store instead. Then users in TaskFlow: a table, a migration, and registration. Then signing in: the cookie, claims, and making every page private by default. Then authorization: each user sees only their own data, and some pages only admins can open. Then the case study: one line missing, and one user can read another’s tasks. And finally, the limits of what we built, and what ASP.NET Core Identity adds.

### Who might attack a small app, and how

{{picture 25-010-0 | Who might attack a small app, and how. Threat Example This chapter's protection A leaked database a backup copied off a server salted, slow password hashes Guessing online trying passwords on the sign-in page lockout; one error message Another user changing an id in the address owner filter; 404 A stolen cookie copied from a shared computer HttpOnly, HTTPS, expiry A tricky link ?returnUrl=https://evil... Url.IsLocalU…}}

Before we start, a useful habit: list who might attack your app, and how. Security people call this a threat model. Even a small task app has six worth knowing. A leaked database. The protection: password hashes that can’t be reversed. Someone guessing passwords on the sign-in page. Lockout, and one error message. Another signed-in user, changing an id in the address. The owner filter, and 404. A stolen cookie. `HttpOnly`, HTTPS, and expiry. A tricky link with an outside return address. `IsLocalUrl`.

And another website submitting a hidden form. The anti-forgery token, from Chapter 19, and `SameSite` cookies. By the end of the chapter, you’ll have seen each protection working, for real.

## Passwords {: data-t="583" }

### Rule one: never store passwords

{{picture 25-011-0 | Rule one: never store passwords. Databases leak. Plan for the day yours does. Store something that can check a password, but can't be turned back into it.}}

Before writing any sign-in code, the most important rule about passwords: never store them. Not in the database, not in a log, not in an email. Why so strict? Because databases leak. Backups get copied, servers get broken into, an employee takes a file home. And people reuse passwords: the password for your little task app is often the password for their email. So we plan for the day the database leaks, and make sure that, even then, nobody learns the passwords.

What we store instead is something that can check a password, but can’t be turned back into it. Let’s build up to it with experiments, in Password Lab.

### A hash: a fingerprint of text

{{picture 25-012-0 | A hash: a fingerprint of text. 'password123' hash function EF92B778BAFE77'E... any text, any length same input > same output always the same length from output > no way back}}

First, the idea of a hash, because everything else builds on it. You give a hash function any text, of any length. It mixes it up in a precise, repeatable way. The same input always gives the same output. And it’s one-way: from the output, there’s no calculation that gives back the input. The output is always the same length, like a fingerprint: it identifies the text, without containing it. To check a password, you don’t need the original: you hash what was typed, and compare fingerprints. The beginning shown here is the real SHA 256 of password 123 as you’ll see in the lab.

### PasswordLab.csproj: ASP.NET Core’s hasher, in a console app

{{code 25/PasswordLab/PasswordLab.csproj 1-15}}

A small console app. One unusual line: a `FrameworkReference` to `Microsoft.ASP`.NET `Core.App`. That gives a console program access to everything that comes with ASP.NET Core, including the password hasher we’ll use. No extra package to install: it’s part of .NET.

### What a leak looks like with plain passwords

{{output 25/PasswordLab}}

The first experiment just prints what a leaked table looks like if passwords are stored as people typed them. Ana’s password, Ben’s, Cleo’s. Anyone holding this file can sign in as all three, here and probably elsewhere. And notice: Ben and Cleo chose the same password. Very common passwords are very common.

## Hashing {: data-t="731" }

### Experiment: sha256

{{code 25/PasswordLab/Program.cs 21-27}}

First idea: a hash. A hash function turns any text into a fixed-length fingerprint, and it only works one way: from the fingerprint, you can’t calculate the text. SHA 256 is a well-known one. Here: the hash of password 123 twice, and of password 124.

### Hashing is not encryption

{{picture 25-016-0 | Hashing is not encryption. Encryption Hashing two-way, with a key one-way, no key e@ secret + key > scrambled @ password > fingerprint e scrambled + key > secret again @ no way back, for anyone e the cookie: the server must read it back @ passwords: we only need to compare Encrypted passwords would be one stolen key away from a full leak. So: hash them.}}

People often say passwords are encrypted. They shouldn’t be, and the difference matters. Encryption is two-way: with the key, the scrambled data can be turned back into the original. That’s right for the sign-in cookie, which the server must read again. Hashing is one-way: there’s no key, and no way back, for anyone, including you. For passwords, that’s exactly right: we never need to read a password, only to check one. If passwords were encrypted, anyone who stole the database and the key would have every password. With hashes, there’s nothing to decrypt.

### The same password, the same hash

{{picture 25-017-0 | The same password, the same hash. Real output - .NET SDK 10.0.114 - PasswordLab $ dotnet run -- sha256 password123 -> EF92B778BAFE771E89245B89ECBCO08A44A4E166C006659911881F3835D4473E94F password123 -> EF92B778BAFE771E89245B89ECBCO08A44A4E166C06659911881F3835D4473E94F password124 -> 33631376724E5D5480FA397DFCF03B66AD47B934AB495174D7058C38F2BB0087}}

64 hexadecimal characters each. Change one letter, and the whole fingerprint changes. To check a password, you hash what was typed, and compare. So far so good. But look at the first two lines: the same password always gives the same hash. In a leaked table, everyone with password 123 would have identical hashes, so you’d see at once who shares a password. And there’s something worse.

### Experiment: lookup — cracking with a table

{{picture 25-018-0 | Experiment: lookup — cracking with a table. Real output - .NET SDK 10.0.114 - PasswordLab $ dotnet run -- Lookup EF92B778BAFE771E.. -> password123 F49EEBBDC2D2DA9F.. -> (not in the table) 1C8BFE8F801D7974.. -> Letmein}}

{{picture 25-018-1 | CHECKPOINT - PAUSE AND THINK. A leaked table has SHA-256 hashes of passwords. Why is that almost as bad as plain passwords? Common passwords can be looked up in A) SHA-256 can be decrypted bs a precomputed table rc) The hashes contain the email D lt isn't bad}}

An attacker can hash a list of common passwords once, in advance, and keep a table: hash to password. Then cracking a leaked hash is just looking it up. This experiment does that with five common passwords. Two of the three leaked hashes are found instantly: password 123 and let me in. Only the unusual one survived. Real attackers use lists of millions of real passwords from earlier leaks.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-019-0 | CHECKPOINT - PAUSE AND THINK. A leaked table has SHA-256 hashes of passwords. Why is that almost as bad as plain passwords? Common passwords can be looked up in A) SHA-256 can be decrypted bs ) a precomputed table rc) The hashes contain the email D lt isn't bad Real experiment: 2 of 3 leaked hashes were found instantly by a 5-word table.}}

A checkpoint. A leaked table contains unsalted SHA 256 hashes. Why is that almost as bad as plain passwords?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Hashes can’t be decrypted, but they don’t need to be: common passwords are hashed in advance, and looked up. Our five-word table found two of the three. Attackers’ tables have millions.

</details>

### Experiment: hash-twice — PasswordHasher adds salt

{{picture 25-020-0 | Experiment: hash-twice — PasswordHasher adds salt. Real output - .NET SDK 10.0.114 - PasswordLab $ dotnet run -- hash-twice AQAAAATAAYagAAAAEMLES/011nwCxLYLaLSNPrLtqPjt5LbinvBD/YjU33GN6yVZqkOR21pFTHbOfiDUBA== AQAAAATAAYagAAAAEGn9d0L5QbufnSDhj ZNVH1GEUZk4azx6u2FE/LqjkYCFbLf2pr279egLzDj8rKYtzw==}}

Now ASP.NET Core’s `PasswordHasher`, the same one ASP.NET Core Identity uses. Hash password 123, twice. Two completely different results. Each time, the hasher picks a random value, called a salt, mixes it with the password, and stores the salt inside the result. So identical passwords no longer have identical hashes, and a precomputed table is useless: the attacker would need a separate table for every possible salt. Both strings start the same, AQAAAAIAAYag, because the beginning describes the method, as the next experiment shows.

### Salt: why every result is different

{{picture 25-021-0 | Salt: why every result is different. Register: a random salt salt + password store: settings + salt + result 16 bytes, new every time hashed 100,000 times one Base64 string results equal? same salt + typed password Sign in: read the salt Success / Failed hashed the same way from the stored string}}

Here’s how salting works, from registration to sign-in. At registration, a random salt is created: 16 bytes, new every time. The salt and the password are hashed together, a hundred thousand times. And everything is stored together: the settings, the salt, and the result. At sign-in, the salt is read back from that stored string. The typed password is hashed with that same salt, the same way. And the results are compared. The salt isn’t secret: it doesn’t need to be. Its job is to make every stored hash unique, so that each one must be attacked separately.

### Experiment: verify

{{picture 25-022-0 | Experiment: verify. PasswordLab/Program.cs case 'verify' string stored = hasher.HashPassword(user, 'sunflower2026'); Console .WriteLine($'right password: thasher .VerifyHashedPassword(user, stored, 'sunflower2026') ).. gle qu wrong or ep ep Ha edP or ep ore ' ower2026 ' break;}}

If every hash is different, how do you check a password? You don’t compare hashes yourself. `VerifyHashedPassword` takes the stored string and the typed password. It reads the salt from the stored string, hashes the typed password with that same salt, and compares. Here: the right password, and the same password with a capital S.

### Success, and Failed

{{picture 25-023-0 | Success, and Failed. Real output - .NET SDK 10.0.114 - PasswordLab $ dotnet run -- verify right password: Success wrong password: Failed}}

Right password: Success. Capital S: Failed. Passwords are case-sensitive, unlike our email addresses. There’s also a third possible answer, Success Rehash Needed, meaning: correct, but stored with old settings. TaskFlow will use it to upgrade old hashes quietly.

### SuccessRehashNeeded: upgrading old hashes quietly

{{picture 25-024-0 | SuccessRehashNeeded: upgrading old hashes quietly. Correct password Stored years ago Hash it again now || Save the new hash typed fewer rounds Verify: today's settings nobody notices (older settings) SuccessRehashNeeded}}

Why does `SuccessRehashNeeded` exist? Over the years, computers get faster, and the recommended number of rounds goes up. `PasswordHasher`’s defaults have been raised before. A hash stored years ago used the older settings. When that user signs in, with the correct password, the hasher says: correct, but old. At that moment, and only then, you have the real password in hand, so you can hash it again with today’s settings. And save it. Over time, every active user’s hash is upgraded, without anyone being asked to change their password. TaskFlow does this in Check Async.

### Experiment: inside — what the stored text contains

{{picture 25-025-0 | Experiment: inside — what the stored text contains. Cx x) Real output - .NET SDK 10.0.114 - PasswordLab $ dotnet run -- inside total bytes: 61 format marker: 1 (1 = version 3 format) PRF: 2 (@ = SHA1, 1 = SHA256, 2 = SHA512) iterations: 100, 000 salt Length: 16 bytes salt: FFEF79C04AB673B7FE01A655C772CCF7 derived key: 32 bytes}}

What’s inside that string? This experiment decodes it. 61 bytes. A format marker: one, for version three of the format. The PRF, the function used inside: two, meaning SHA 512. Iterations: 100 thousand. A sixteen-byte salt, different every time. And the 32 bytes of the result. The key number is the iterations. The hasher doesn’t hash once: it runs the hash function a hundred thousand times in a row, using a method called PBKDF two. That’s deliberately slow. Everything needed to check a password is stored in this one string, so the settings can be raised in future versions, and old hashes still verify.

### CHECKPOINT - PAUSE AND THINK

{{picture 25-026-0 | CHECKPOINT - PAUSE AND THINK. The salt is stored openly inside the hash string. Is that a problem? A) Yes: it should be secret Cs ) No: its job is to make each hash unique, not to be secret rc) Only for admins D Only on SQLite Each hash must be attacked separately; knowing the salt doesn't help reverse it.}}

Checkpoint. The salt is stored right there, in the hash string, for anyone with the database to see. Is that a problem?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. No. The salt isn’t a secret: its job is to make every hash unique, so precomputed tables are useless and every password must be attacked separately, slowly.

</details>

### Experiment: speed — slow on purpose

{{picture 25-027-0 | Experiment: speed — slow on purpose. Real output - .NET SDK 10.0.114 - PasswordLab $ dotnet run -- speed SHA-256: 1,000,000 guesses in 1,410 ms PasswordHasher: 20 guesses in 1,830 ms (about 91.5 ms each)}}

Why slow? This experiment measures it, on the computer that made this course. 1,000,000 guesses in 1,410 milliseconds for plain SHA 256. And `PasswordHasher`: 20 guesses in 1,830 milliseconds (about 91.5 milliseconds each). For your app, a fraction of a second per sign-in doesn’t matter: people sign in rarely. For an attacker trying millions of guesses against a leaked hash, it’s the difference between minutes and years. Attackers use much faster hardware than this, so the absolute numbers change, but the ratio is the point: each guess costs the attacker the same hundred thousand rounds that your server pays once.

### Guided exercise 1: run the password experiments

{{picture 25-028-0 | Guided exercise 1: run the password experiments. Step Do this You should see 1 cd ch25/code/PasswordLab; dotnet build Build succeeded dotnet run -- sha256 the first two lines are identical dotnet run -- hash-twice (run it twice) four different strings, all starting AQAAAAIAAYag dotnet run -- verify Success, then Failed dotnet run -- inside iterations: 100,000; salt: 16 bytes dotnet run -- speed your own computer's nu…}}

Guided exercise one: run the experiments yourself, and compare with what you saw. Build Password Lab. Run the SHA 256 experiment, and check that the same password gives the same hash. Run hash twice, two times. Four different results, all starting the same way. Verify: success, then failed for the wrong capital letter. Inside: check the iterations and the salt length. And speed: your numbers will differ from mine, because your computer is different. The ratio is what matters. Try changing the experiments: a longer password, a different one.

### Passwords: what to remember

{{picture 25-029-0 | Passwords: what to remember. | Never store passwords; store a hash | A plain hash: same password, same hash | A salt makes every hash different | Many rounds make every guess expensive | Use PasswordHasher; verify with VerifyHashedPassword}}

Passwords, in five lines. Never store passwords, only something that can check them. A plain hash gives the same result for the same password, so tables crack it. A random salt, stored with the hash, makes every result different. A hundred thousand rounds make each guess expensive for an attacker. Use `PasswordHasher` to hash, and `VerifyHashedPassword` to check.

### What ’slow’ means for an attacker (this computer)

{{picture 25-030-0 | What ’slow’ means for an attacker (this computer). Guesses per second (measured) 709,220 10.9 Every 6-letter lowercase password (26° = 7 minutes 327 days 308,915,776)}}

Let’s turn the measurement into something concrete, with simple arithmetic on the numbers this computer produced. Guesses per second: about 709,220 with SHA 256 and about 11 with `PasswordHasher`, on one processor core. Now, every possible password of six small letters: 26 to the power six, about 300 million. With SHA 256 trying them all takes about 7 minutes. With `PasswordHasher`, about 327 days. Real attackers have far faster hardware, and many machines, so divide both numbers by a lot. But the ratio stays, and a long password multiplies the work enormously: every extra letter multiplies it by 26.

### Password rules for any app you build

{{picture 25-031-0 | Password rules for any app you build. Store a salted, slow hash (PasswordHasher) a leak doesn't reveal passwords Never invent your own scheme experts' code has been attacked for years Never log passwords, or the form that holds them logs are read by many, kept for long Long beats complicated: 10+ characters length is what makes guessing hard The same message for 'no such email' and don't confirm which emails have acc…}}

Here are the password rules to follow in every app you build. Store a salted, slow hash, made by a proven library, like `PasswordHasher`. Never invent your own scheme. The experts’ code has been attacked, and fixed, for years. Never log a password, or a form that contains one. Prefer length over complicated rules. A long passphrase is easier to remember and harder to guess than a short password full of symbols. TaskFlow asks for at least ten characters. Give the same message for an unknown email and a wrong password, so nobody can use your sign-in page to find out who has an account. And limit wrong guesses, so nobody can try thousands of passwords through your sign-in page. TaskFlow will do all six.

### Long, or complicated?

{{picture 25-032-0 | Long, or complicated?. Short and complicated Long and simple 'P@sswoOrd!' 'blue-bicycle-77' e hard to remember, so reused @ easy to remember © predictable substitutions (@ for a, O for o) @ many more possibilities to try e in every attacker's list @ best of all: made by a password manager}}

Which is better: short and complicated, or long and simple? P at ssw zero rd exclamation mark looks complicated, but the substitutions are exactly what attackers try first, and passwords like it appear in every leaked list. And because they’re hard to remember, people reuse them. Blue bicycle 77 is easy to remember, and much longer, which multiplies the number of possibilities an attacker must try. Better still: a long random password from a password manager, which the autocomplete attributes in our forms help with. That’s why TaskFlow asks for at least ten characters, and nothing else. Ben’s password in the tests is blue bicycle 77.

### Checking against leaked passwords

{{picture 25-033-0 | Checking against leaked passwords. The idea Why it works refuse passwords that already appear in attackers try those first; a rare long public lists of leaked passwords password isn't in the lists}}

One more modern practice, worth knowing about. Some sites refuse any new password that already appears in public lists of leaked passwords. Services exist that let you check, without sending the password itself. It works because attackers try exactly those lists first, as our lookup experiment did on a tiny scale. A long, unusual password won’t be in them. TaskFlow doesn’t do this check, but it’s a good idea for a real product, and it’s the kind of rule that security guidance now recommends over symbols and digits.

{{sim hashing}}

