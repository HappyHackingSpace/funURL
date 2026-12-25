# funURL

[English](README.md) · Kurmancî

funURL amûreke rêza fermanê ye ku wekî kêreke Swîsrî ji bo URLan hatiye sêwirandin. Ew URLyekê wekî têketin digire (bi rêya stdin, flagên rêza fermanê an argumanan) û ji bo parsekirin, piştrastkirin, guhertin, encode/decodekirin û birêvebirina bi bandor a URLan rêzeke operasyonan pêşkêş dike.

## Pêdivî

- .NET 10+

## Sazkirin

### Amûra .NET

```bash
dotnet tool install --global funurl
```

### Daxistina binaryê

Binarya herî dawî ji bo platforma xwe ji rûpela [Releases](https://github.com/HappyHackingSpace/funURL/releases) dakêşe.

| Platform | Pel |
|----------|------|
| Linux x64 | `funurl-linux-x64.zip` |
| Linux ARM64 | `funurl-linux-arm64.zip` |
| macOS ARM64 (Apple Silicon) | `funurl-osx-arm64.zip` |
| Windows x64 | `funurl-win-x64.zip` |
| Windows ARM64 | `funurl-win-arm64.zip` |

## Taybetmendî

### Parsekirina URLyê

Pêkhateyên taybet ji URLyekê derxe:

```bash
# Parse all URL components
funurl parse https://subdomain.vulnerabletarget.com/path?query=value#fragment

# Extract specific components
funurl parse -c https://vulnerabletarget.com     # Extract protocol/scheme
funurl parse -s https://subdomain.vulnerabletarget.com    # Extract subdomain
funurl parse -t https://vulnerabletarget.com     # Extract top-level domain
funurl parse -n https://vulnerabletarget.com     # Extract hostname
funurl parse -p https://vulnerabletarget.com/path    # Extract path
funurl parse -q https://vulnerabletarget.com/?key=value    # Extract query parameters
funurl parse -f https://vulnerabletarget.com/#section    # Extract fragments
```

### Guhertina URLyê

Pêkhateyên URLyê lê zêde bike, jê bibe an nû bike:

```bash
# Change protocol
funurl modify -c https http://vulnerabletarget.com

# Update path
funurl modify -p /new/path https://vulnerabletarget.com/old/path

# Change query string
funurl modify -q "key1=value1&key2=value2" https://vulnerabletarget.com?old=param

# Update fragment
funurl modify -f "new-section" https://vulnerabletarget.com#old-section
```

### Encodekirina URLyê

URL an pêkhateyên URLyê encode bike:

```bash
# Path-encode a URL
funurl encode "hello world"

# Query component encoding
funurl encode -c "param=value with spaces"
```

### Decodekirina URLyê

URL an pêkhateyên URLyê decode bike:

```bash
# Path-decode a URL
funurl decode "hello%20world"

# Query component decoding
funurl decode -c "param%3Dvalue%20with%20spaces"
```

### Rakirina URLyên dubare

```bash
funurl dedupe "https://google.com" "https://google.com/home?qs=value" "https://google.com/home?qs=secondValue" "https://google.com/home?qs=newValue&secondQs=anotherValue" "https://google.com/home?qs=asd&secondQs=das" "https://site.com/api/users/123" "https://site.com/api/users/222" "https://site.com/api/users/412/profile" "https://site.com/users/photos/photo.jpg" "https://site.com/users/photos/myPhoto.jpg" "https://site.com/users/photos/photo.png" "https://google.com/home/?q=2&d=asd" "https://my.site/profile?param1=1&param2=2" "https://my.site/profile?param3=3"

cat urls.txt | funurl dedupe
```

## Rêbazên têketinê

funURL ji bo dayîna têketinê gelek rêyan piştgirî dike:

1. Bi rêya argumana rêza fermanê:
   ```bash
   funurl parse https://vulnerabletarget.com
   ```

2. Bi rêya têketina standard (pipe an înteraktîf):
   ```bash
   echo "https://vulnerabletarget.com" | funurl parse
   # Or
   funurl parse  # Then type the URL and press Enter
   ```

## Mînak

```bash
# Parse a URL and extract all components
funurl parse https://user:pass@sub.vulnerabletarget.com:8080/path/to/page?query=string#fragment  # trufflehog:ignore

# Encode a query parameter
funurl encode -c "search=special chars: &?=+"

# Decode a path component
funurl decode "my%20encoded%20path"

# Change protocol and path in one command
funurl modify -c https -p /new/path http://vulnerabletarget.com/old
```

## Beşdarî

Hack bike! Ji bîr neke ku [CONTRIBUTING](./CONTRIBUTING.md) bişopînî

---

Happy Hacking Space
