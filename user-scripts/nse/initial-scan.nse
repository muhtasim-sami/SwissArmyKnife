-- Custom NSE script — read more at https://nmap.org/book/nse.html
-- Required sections: portrule or hostrule, plus an action function.

local shortport = require 'shortport'
local stdnse    = require 'stdnse'

description = [[
  Short description of what this script checks.
]]

author = 'Tool Manager'
license = 'Same as Nmap'
categories = {'safe'}

-- Run only against HTTP ports (or change to any rule you need).
portrule = shortport.http

action = function(host, port)
  return 'hello from custom script against ' .. host.ip .. ':' .. tostring(port.number)
end
